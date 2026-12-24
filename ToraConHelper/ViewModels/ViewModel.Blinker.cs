using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using System;
using ToraConHelper.Services.TelemetryActions;
using Vortice.DirectInput;

namespace ToraConHelper.ViewModels;

public partial class ViewModel
{
    [ObservableProperty]
    private bool blinkerLikeRealCarActionEnabled;

    partial void OnBlinkerLikeRealCarActionEnabledChanged(bool oldValue, bool newValue)
    {
        OnActionEnabledChanged<BlinkerLikeRealCarAction>(oldValue, newValue);
        Save();
    }

    [ObservableProperty]
    private bool blinkerLikeRealCarDInputActionEnabled;

    partial void OnBlinkerLikeRealCarDInputActionEnabledChanged(bool oldValue, bool newValue)
    {
        OnActionEnabledChanged<BlinkerLikeRealCarDInputAction>(oldValue, newValue);
        UpdateBlinkerDInputJoyStickType(BlinkerDInputJoyStickType);
        Save();
    }

    [ObservableProperty]
    private BlinkerJoyStickType blinkerDInputJoyStickType;

    partial void OnBlinkerDInputJoyStickTypeChanged(BlinkerJoyStickType value)
    {
        UpdateBlinkerDInputJoyStickType(value);
        Save();
    }

    private void UpdateBlinkerDInputJoyStickType(BlinkerJoyStickType value)
    {
        var action = App.Current.Services.GetService<BlinkerLikeRealCarDInputAction>();

        // 右レバー（左ハンドル）
        if (value == BlinkerJoyStickType.RightStick)
        {
            action!.LeftBlinkerJoyStick = JoystickOffset.Buttons46;
            action!.RightBlinkerJoyStick = JoystickOffset.Buttons45;
        }
        // 左レバー（右ハンドル）
        else
        {
            action!.LeftBlinkerJoyStick = JoystickOffset.Buttons39;
            action!.RightBlinkerJoyStick = JoystickOffset.Buttons40;
        }
    }

    [ObservableProperty]
    private bool blinkerHideOnSteeringActionEnabled;

    partial void OnBlinkerHideOnSteeringActionEnabledChanged(bool oldValue, bool newValue)
    {
        OnActionEnabledChanged<IBlinkerHideOnSteeringAction>(oldValue, newValue);
        Save();
    }

    // ハンドル回転角
    [ObservableProperty]
    private int steeringRotationAngle;

    partial void OnSteeringRotationAngleChanged(int value)
    {
        BlinkerHideBySteeringAngleChanged();
        BlinkerForLaneChangeSteeringAngleChanged();
        Save();
    }

    // ウィンカー消す角度
    [ObservableProperty]
    private int blinkerHideBySteeringAngle;

    partial void OnBlinkerHideBySteeringAngleChanged(int newValue)
    {
        BlinkerHideBySteeringAngleChanged();
        Save();
    }

    private void BlinkerHideBySteeringAngleChanged()
    {
        var action = App.Current.Services.GetService<IBlinkerHideOnSteeringAction>();
        // 角度から相対値に変換
        action!.BlinkerHidePosition = (float)BlinkerHideBySteeringAngle / (SteeringRotationAngle / 2);
    }

    // 車線変更ウィンカーアクション
    [ObservableProperty]
    private bool blinkerForLaneChangeEnabled;

    partial void OnBlinkerForLaneChangeEnabledChanged(bool oldValue, bool newValue)
    {
        OnActionEnabledChanged<BlinkerForLaneChangeAction>(oldValue, newValue);
        Save();
    }

    // 車線変更ウィンカー監視開始速度
    [ObservableProperty]
    private int blinkerForLaneChangeLimitSpeedKph;

    partial void OnBlinkerForLaneChangeLimitSpeedKphChanged(int value)
    {
        var action = App.Current.Services.GetService<BlinkerForLaneChangeAction>();
        action!.LowerLimitKph = value;
        Save();
    }

    // 車線変更ウィンカー監視範囲ステアリング角度
    [ObservableProperty]
    private int blinkerForLaneChangeSteeringAngle;

    partial void OnBlinkerForLaneChangeSteeringAngleChanged(int value)
    {
        BlinkerForLaneChangeSteeringAngleChanged();
        Save();
    }

    private void BlinkerForLaneChangeSteeringAngleChanged()
    {
        var action = App.Current.Services.GetService<BlinkerForLaneChangeAction>();
        // 角度から相対値に変換
        action!.SteeringLimit = (float)BlinkerForLaneChangeSteeringAngle / (SteeringRotationAngle / 2);
    }

    // 車線変更ウィンカーオフまでの時間(秒)
    [ObservableProperty]
    private int blinkerForLaneChangeOffSeconds;

    partial void OnBlinkerForLaneChangeOffSecondsChanged(int value)
    {
        var action = App.Current.Services.GetService<BlinkerForLaneChangeAction>();
        action!.OffTime = TimeSpan.FromSeconds(value);
        Save();
    }

    // リバース時に自動的にフラッシャーを点灯させるアクション
    [ObservableProperty]
    public bool autoFlasherAtReverseActionEnabled;

    partial void OnAutoFlasherAtReverseActionEnabledChanged(bool oldValue, bool newValue)
    {
        OnActionEnabledChanged<AutoFlasherAtReverseAction>(oldValue, newValue);
        Save();
    }

    // リバース解除した時にフラッシャーが点灯していても無視するかどうか
    [ObservableProperty]
    public bool ignoreFlasherOffWhenReverseOff;

    partial void OnIgnoreFlasherOffWhenReverseOffChanged(bool value)
    {
        var action = App.Current.Services.GetService<AutoFlasherAtReverseAction>();
        action!.IgnoreFlasherOffWhenReverseOff = value;
        Save();
    }
}
