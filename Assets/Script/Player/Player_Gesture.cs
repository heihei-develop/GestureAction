using Hei.Input;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI.Extensions;

namespace Hei.PC
{
    [RequireComponent(typeof(CharacterController))]
    public partial class Player : MonoBehaviour
    {
        [Header("Gesture")]
        [SerializeField] float m_gestureDeadzone = 0.1f;

        [Header("向き先")]
        [SerializeField] Quaternion m_defaultRotateOffset;

        [Header("Rotation Settings")]
        [SerializeField] float m_rotationSpeed = .1f;
        [SerializeField] float m_rotationXYDeadzone = 0.01f;

        [Header("武器の向き計算関連")]
        [SerializeField] int m_stableSampleCount = 8;
        [SerializeField] int m_reactiveSampleCount = 2;
        [SerializeField, Range(0, 180)] float m_curveThresholdMin = 10.0f;
        [SerializeField, Range(0, 180)] float m_curveThresholdMax = 60.0f;

        public IReadOnlyList<Vector2> LeftPoints => m_leftPoints;
        public IReadOnlyList<Vector2> RightPoints => m_rightPoints;
        [SerializeField, ReadOnly] private List<Vector2> m_leftPoints = new();
        [SerializeField, ReadOnly] private List<Vector2> m_rightPoints = new();

        private void UpdateGesture()
        {
            UpdateLeftHand();
            UpdateRightHand();
        }

        void UpdateLeftHand()
        {
            if (m_leftHand == null) { return; }
            if (!InputManager.instance.LeftHandWasPressedThisFrame) { return; }

            List<Vector2> points;
            var updated = UpdatePoints(InputManager.instance.LeftHand, m_leftPoints, out points);
            if (!updated) { return; }

            m_leftPoints = points;
            ApplyGestureRotation(m_leftHand, InputManager.instance.LeftHand, m_leftPoints);
        }

        void UpdateRightHand()
        {
            if (m_rightHand == null) { return; }
            if (!InputManager.instance.RightHandIsPressed) { return; }

            List<Vector2> points;
            var updated = UpdatePoints(InputManager.instance.RightHand, m_rightPoints, out points);
            if (!updated) { return; }

            m_rightPoints = points;
            ApplyGestureRotation(m_rightHand, InputManager.instance.RightHand, m_rightPoints);
        }

        bool UpdatePoints(InputAction button, IReadOnlyList<Vector2> original, out List<Vector2> points)
        {
            points = original.ToList();
            if (!button.IsPressed()) { return false; }

            var prevPoint = points.Count == 0 ? Vector2.zero : points[^1];
            var look = InputManager.instance.Look;
            var pos = prevPoint + look;

            // ジェスチャー新しく始まるならリセット
            if (button.WasPressedThisFrame())
            {
                points.Clear();
                points.Add(pos);
                return true;
            }
            else
            {
                var delta = pos - points[^1];
                var updated = delta.sqrMagnitude > m_gestureDeadzone;
                if (!updated) { return updated; }

                points.Add(pos);
                return updated;
            }
        }

        void ApplyGestureRotation(Transform target_transform, InputAction button, IReadOnlyList<Vector2> points)
        {
            // クリックするたびリセットする
            if (button.WasPressedThisFrame() || points.Count < 2)
            {
                target_transform.rotation = transform.rotation * m_defaultRotateOffset;
                return;
            }

            // 動き
            Vector2 delta = points[^1] - points[^2];

            // デッドゾーン
            if (delta.sqrMagnitude < m_rotationXYDeadzone) return;

            // 武器の向きを決める
            var dir = GetBlendedDirection(points);
            var newRotateZ = Mathf.Atan2(dir.x, -dir.y) * Mathf.Rad2Deg;

            // 回転する
            var temp_rotate = Quaternion.LookRotation(target_transform.forward, Vector3.up);
            temp_rotate *= Quaternion.Euler(delta.y * -m_rotationSpeed,
                                            delta.x * m_rotationSpeed,
                                            newRotateZ);
            target_transform.rotation = temp_rotate;
        }

        #region 武器の向きの決め方

        #region 移動平均（スムージング）

        // 移動平均（スムージング） ← 最もシンプルで効果的
        Vector2 GetSmoothedDirection(IReadOnlyList<Vector2> points, int sampleCount = 5)
        {
            if (points.Count < 2) return Vector2.zero;

            int from = Mathf.Max(0, points.Count - sampleCount - 1);
            int to = points.Count - 1;

            Vector2 dir = Vector2.zero;
            for (int i = from; i < to; i++)
            {
                dir += (points[i + 1] - points[i]);
            }
            return dir.normalized;
        }

        #endregion

        #region 指数移動平均（EMA）

        // 指数移動平均（EMA）← バランスが良くておすすめ
        Vector2 emaDirection = Vector2.zero;
        float emaAlpha = 0.4f; // 0に近い→安定重視 / 1に近い→反応重視
        float GetEMADegress(List<Vector2> points)
        {
            if (points.Count < 2) return 0;

            Vector2 rawDir = (points[^1] - points[^2]).normalized;

            // EMAで方向を更新
            emaDirection = Vector2.Lerp(emaDirection, rawDir, emaAlpha).normalized;

            float angle = Mathf.Atan2(emaDirection.x, -emaDirection.y) * Mathf.Rad2Deg;
            return angle;
            //hand.rotation = Quaternion.Euler(0, 0, angle);
        }

        #endregion

        #region 速度ベースで適応

        // 速度ベースで適応（直感的に理解しやすい）
        // マウスが速く動いている = カーブ中の可能性が高い → サンプル減らす
        Vector2 GetVelocityAdaptiveDirection(List<Vector2> points)
        {
            if (points.Count < 2) return Vector2.zero;

            Vector2 lastDelta = points[^1] - points[^2];
            float speed = lastDelta.magnitude;

            // 速いほどサンプル数を減らして反応速度を上げる
            int sampleCount = Mathf.RoundToInt(Mathf.Lerp(m_stableSampleCount, 2, Mathf.InverseLerp(0, 20, speed)));

            return GetSmoothedDirection(points, sampleCount);
        }

        #endregion

        #region 双方向ブレンド

        Vector2 GetBlendedDirection(IReadOnlyList<Vector2> points)
        {
            //if (points.Count < 6) return GetSmoothedDirection(points, 2);
            if (points.Count < 2) return Vector2.zero;

            // 安定版（多点平均）
            Vector2 stableDir = GetSmoothedDirection(points, m_stableSampleCount);
            // 即反応版（直近2点）
            Vector2 reactiveDir = GetSmoothedDirection(points, m_reactiveSampleCount);

            // カーブ度合いを測定
            float curvature = Vector2.Angle(stableDir, reactiveDir); // 0〜180度
            float t = Mathf.InverseLerp(m_curveThresholdMin, m_curveThresholdMax, curvature); // 10度以下→安定、60度以上→反応

            return Vector2.Lerp(stableDir, reactiveDir, t).normalized;
        }

        #endregion

        #endregion
    }
}


//using System;
// using System.Collections.Generic;
// using System.Linq;
// using UnityEngine;
// using UnityEngine.InputSystem;
 
// public class GestureController : MonoBehaviour
//{
//    [Header("References")]
//    [SerializeField] DrawLine m_drawLine;

//    [Header("向き先")]
//    [SerializeField] Transform m_chara;
//    [SerializeField] Quaternion m_defaultRotateOffset;

//    [Header("Rotation Settings")]
//    [SerializeField] float m_rotationSpeed = 5f;
//    [SerializeField] float m_rotationXYDeadzone = 0.01f;

//    [Header("武器の向き計算関連")]
//    [SerializeField] int m_stableSampleCount = 8;
//    [SerializeField] int m_reactiveSampleCount = 2;
//    [SerializeField, Range(0, 180)] float m_curveThresholdMin = 10.0f;
//    [SerializeField, Range(0, 180)] float m_curveThresholdMax = 60.0f;

//    void Update()
//    {
//        var mouse = Mouse.current;
//        if (mouse == null || m_drawLine == null) return;

//        if (mouse.leftButton.isPressed && m_drawLine.Updated)
//        {
//            ApplyGestureRotation();
//        }
//    }

//    void ApplyGestureRotation()
//    {
//        var points = m_drawLine.GesturePoints.ToList();

//        // クリックするたびリセットする
//        if (Mouse.current.leftButton.wasPressedThisFrame || points.Count < 2)
//        {
//            transform.rotation = m_chara.rotation * m_defaultRotateOffset;
//            return;
//        }

//        // 動き
//        Vector2 delta = points[^1] - points[^2];

//        // デッドゾーン
//        if (delta.sqrMagnitude < m_rotationXYDeadzone) return;

//        // 武器の向きを決める
//        var dir = GetBlendedDirection(points);
//        var newRotateZ = Mathf.Atan2(dir.x, -dir.y) * Mathf.Rad2Deg;

//        // 回転する
//        var temp_rotate = Quaternion.LookRotation(transform.forward, Vector3.up);
//        temp_rotate *= Quaternion.Euler(delta.y * -m_rotationSpeed,
//                                        delta.x * m_rotationSpeed,
//                                        newRotateZ);
//        transform.rotation = temp_rotate;
//    }

//    #region 武器の向きの決め方

//    #region 移動平均（スムージング）

//    // 移動平均（スムージング） ← 最もシンプルで効果的
//    Vector2 GetSmoothedDirection(List<Vector2> points, int sampleCount = 5)
//    {
//        if (points.Count < 2) return Vector2.zero;

//        int from = Mathf.Max(0, points.Count - sampleCount - 1);
//        int to = points.Count - 1;

//        Vector2 dir = Vector2.zero;
//        for (int i = from; i < to; i++)
//        {
//            dir += (points[i + 1] - points[i]);
//        }
//        return dir.normalized;
//    }

//    #endregion

//    #region 指数移動平均（EMA）

//    // 指数移動平均（EMA）← バランスが良くておすすめ
//    Vector2 emaDirection = Vector2.zero;
//    float emaAlpha = 0.4f; // 0に近い→安定重視 / 1に近い→反応重視
//    float GetEMADegress(List<Vector2> points)
//    {
//        if (points.Count < 2) return 0;

//        Vector2 rawDir = (points[^1] - points[^2]).normalized;

//        // EMAで方向を更新
//        emaDirection = Vector2.Lerp(emaDirection, rawDir, emaAlpha).normalized;

//        float angle = Mathf.Atan2(emaDirection.x, -emaDirection.y) * Mathf.Rad2Deg;
//        return angle;
//        //hand.rotation = Quaternion.Euler(0, 0, angle);
//    }

//    #endregion

//    #region 速度ベースで適応

//    // 速度ベースで適応（直感的に理解しやすい）
//    // マウスが速く動いている = カーブ中の可能性が高い → サンプル減らす
//    Vector2 GetVelocityAdaptiveDirection(List<Vector2> points)
//    {
//        if (points.Count < 2) return Vector2.zero;

//        Vector2 lastDelta = points[^1] - points[^2];
//        float speed = lastDelta.magnitude;

//        // 速いほどサンプル数を減らして反応速度を上げる
//        int sampleCount = Mathf.RoundToInt(Mathf.Lerp(m_stableSampleCount, 2, Mathf.InverseLerp(0, 20, speed)));

//        return GetSmoothedDirection(points, sampleCount);
//    }

//    #endregion

//    #region 双方向ブレンド

//    Vector2 GetBlendedDirection(List<Vector2> points)
//    {
//        //if (points.Count < 6) return GetSmoothedDirection(points, 2);
//        if (points.Count < 2) return Vector2.zero;

//        // 安定版（多点平均）
//        Vector2 stableDir = GetSmoothedDirection(points, m_stableSampleCount);
//        // 即反応版（直近2点）
//        Vector2 reactiveDir = GetSmoothedDirection(points, m_reactiveSampleCount);

//        // カーブ度合いを測定
//        float curvature = Vector2.Angle(stableDir, reactiveDir); // 0〜180度
//        float t = Mathf.InverseLerp(m_curveThresholdMin, m_curveThresholdMax, curvature); // 10度以下→安定、60度以上→反応

//        return Vector2.Lerp(stableDir, reactiveDir, t).normalized;
//    }

//    #endregion

//    #endregion
//}




/*
 * マウスのスピードで向きが変わる
 * 　・遅い = 構え
 * 　・速い = 攻撃
 * 　・時間も考慮しなきゃいけない
 * 　　　クリック0.?s後から向きを決める
 */