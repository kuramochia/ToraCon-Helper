using SCSSdkClient.Input;
using SCSSdkClient.Object;
using System;

namespace ToraConHelper.Services.TelemetryActions;

/// <summary>
/// 新旧 BlinkerHideOnSteeringAction 差し替え用
/// </summary>
public interface IBlinkerHideOnSteeringAction : ITelemetryAction
{
    float BlinkerHidePosition { get; set; }
}

// ウィンカー方向から戻すときにキャンセルカムを通過したらウィンカーを消すアクション
public class BlinkerHideOnSteeringAction2 : TelemetryActionBase, IBlinkerHideOnSteeringAction
{
    private const int NoDirection = 0;
    private const int LeftDirection = 1;
    private const int RightDirection = -1;

    /// <summary>
    /// 遊び幅をカム間隔に対する割合で決める係数（2.5%）。
    /// </summary>
    private const float SteeringPlaySpacingRatio = 0.025f;

    // 戻し方向の微小変動を無視する幅。カム間隔に対する割合と上限の小さい方を使う。
    private const double MaxSteeringDeadband = 0.001;
    private const double SteeringDeadbandSpacingRatio = 0.01;

    // 浮動小数点の丸め誤差を補正する幅。カム間隔の一定割合を超えないようにする。
    private const double MaxRoundingSpacingRatio = 0.001;
    private const double SteeringRoundingRatio = 0.00000012;

    /// <summary>
    /// キャンセルカムの位置と間隔（0より大きく1以下）。
    /// </summary>
    public float BlinkerHidePosition { get; set; } = 1f;

    /// <summary>
    /// カム間隔に対する遊び幅（正規化値）。
    /// </summary>
    private float BlinkerHidePlayPosition => BlinkerHidePosition * SteeringPlaySpacingRatio;

    private readonly Action<bool> _cancelBlinker;
    private float? _previousSteering;
    private float? _startingSteering;
    private float _previousCamSpacing;
    private int _direction;
    private bool _hasSteeredInBlinkerDirection;

    public BlinkerHideOnSteeringAction2() : this(CancelBlinker) { }

    internal BlinkerHideOnSteeringAction2(Action<bool> cancelBlinker)
    {
        _cancelBlinker = cancelBlinker;
    }

    public override bool OnTelemetryUpdated(SCSTelemetry telemetry)
    {
        var left = telemetry.TruckValues.CurrentValues.LightsValues.BlinkerLeftActive;
        var right = telemetry.TruckValues.CurrentValues.LightsValues.BlinkerRightActive;
        var direction = left ? LeftDirection : right ? RightDirection : NoDirection;
        var spacing = BlinkerHidePosition;
        var steering = telemetry.ControlValues.GameValues.Steering * direction;

        if (direction == NoDirection || !(spacing > 0f && spacing <= 1f))
        {
            Reset();
            return false;
        }

        if (_previousSteering == null || _direction != direction || _previousCamSpacing != spacing)
        {
            _direction = direction;
            _previousCamSpacing = spacing;
            _previousSteering = steering;
            _startingSteering = steering;
            _hasSteeredInBlinkerDirection = false;
            return false;
        }

        var previous = _previousSteering.Value;
        var deadband = Math.Min(MaxSteeringDeadband, spacing * SteeringDeadbandSpacingRatio);
        if (steering >= previous)
        {
            if (steering > _startingSteering!.Value + BlinkerHidePlayPosition)
            {
                _hasSteeredInBlinkerDirection = true;
            }
            _previousSteering = steering;
        }
        else if (previous - steering >= deadband)
        {
            // カム上から離れる動きは通過に含めない。
            var rounding = Math.Min(spacing * MaxRoundingSpacingRatio, Math.Max(Math.Abs(previous), Math.Abs(steering)) * SteeringRoundingRatio);
            // カムを間隔の半分だけずらし、前回位置より手前にあるカムを求める。
            var index = Math.Ceiling((previous - rounding) / spacing - 0.5) - 1;
            var cam = (index + 0.5) * spacing;
            if (steering <= cam + rounding)
            {
                // ウィンカー方向へ切った後、戻る方向に通過したカムだけを解除に使う。
                if (!_hasSteeredInBlinkerDirection || cam < 0f)
                {
                    _previousSteering = steering;
                    return false;
                }

                if (BlinkerHidePlayPosition > 0f &&
                    Math.Abs(cam - _startingSteering!.Value) <= BlinkerHidePlayPosition + rounding)
                {
                    _previousSteering = steering;
                    return false;
                }

                Reset();
                _cancelBlinker(direction == LeftDirection);
                return true;
            }
            _previousSteering = steering;
        }
        return false;
    }

    public override void OnActionRemoved()
    {
        Reset();
    }

    private void Reset()
    {
        _previousSteering = null;
        _startingSteering = null;
        _direction = NoDirection;
        _hasSteeredInBlinkerDirection = false;
    }

    private static void CancelBlinker(bool left)
    {
        using var input = new SCSSdkTelemetryInput();
        input.Connect();
        if (left) input.SetLeftBlinker();
        else input.SetRightBlinker();
    }
}
