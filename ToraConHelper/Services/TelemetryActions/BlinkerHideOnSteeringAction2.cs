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

    private readonly Action<bool> _cancelBlinker;
    private float? _previousSteering;
    private float _previousCamSpacing;
    private int _direction;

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
            return false;
        }

        var previous = _previousSteering.Value;
        var deadband = Math.Min(MaxSteeringDeadband, spacing * SteeringDeadbandSpacingRatio);
        if (steering >= previous)
        {
            _previousSteering = steering;
        }
        else if (previous - steering >= deadband)
        {
            // 0はカム位置ではない。カム上からの移動は通過に含めない。
            var rounding = Math.Min(spacing * MaxRoundingSpacingRatio, Math.Max(Math.Abs(previous), Math.Abs(steering)) * SteeringRoundingRatio);
            var index = Math.Ceiling((previous - rounding) / spacing) - 1;
            if (index == 0) index = -1;
            var cam = index * spacing;
            if (steering <= cam + rounding)
            {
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
        _direction = NoDirection;
    }

    private static void CancelBlinker(bool left)
    {
        using var input = new SCSSdkTelemetryInput();
        input.Connect();
        if (left) input.SetLeftBlinker();
        else input.SetRightBlinker();
    }
}
