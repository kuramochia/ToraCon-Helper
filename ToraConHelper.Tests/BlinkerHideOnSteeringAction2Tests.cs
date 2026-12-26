using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SCSSdkClient.Object;
using ToraConHelper.Services.TelemetryActions;

namespace ToraConHelper.Tests;

[TestClass]
public class BlinkerHideOnSteeringAction2Tests
{
    private readonly SCSTelemetry _telemetry = new SCSTelemetry();
    private readonly List<bool> _cancellations = new List<bool>();
    private BlinkerHideOnSteeringAction2 _action = null!;

    [TestInitialize]
    public void Initialize()
    {
        _action = (BlinkerHideOnSteeringAction2)Activator.CreateInstance(
            typeof(BlinkerHideOnSteeringAction2), BindingFlags.Instance | BindingFlags.NonPublic,
            null, new object[] { new Action<bool>(_cancellations.Add) }, null)!;
        _action.BlinkerHidePosition = 0.2f;
    }

    private bool Update(float steering, bool left = true, bool right = false)
    {
        var game = _telemetry.ControlValues.GameValues;
        var lights = _telemetry.TruckValues.CurrentValues.LightsValues;
        typeof(SCSTelemetry.Control.Game).GetProperty(nameof(game.Steering))!.SetValue(game, steering);
        typeof(SCSTelemetry.Truck.Current.Lights).GetProperty(nameof(lights.BlinkerLeftActive))!.SetValue(lights, left);
        typeof(SCSTelemetry.Truck.Current.Lights).GetProperty(nameof(lights.BlinkerRightActive))!.SetValue(lights, right);
        return _action.OnTelemetryUpdated(_telemetry);
    }

    [TestMethod]
    [DataRow(0f, 0.3f, 0.09f, true)]
    [DataRow(0f, -0.3f, -0.09f, false)]
    public void ReturnAcrossCamCancels(float start, float outward, float returned, bool left)
    {
        Assert.IsFalse(Update(start, left, !left));
        Assert.IsFalse(Update(outward, left, !left));
        Assert.IsTrue(Update(returned, left, !left));
        CollectionAssert.AreEqual(new[] { left }, _cancellations);
    }

    [TestMethod]
    public void ReturningAcrossStartCamDoesNotCancelButNextCamDoes()
    {
        Assert.IsFalse(Update(0.5f));
        Assert.IsFalse(Update(0.7f));
        Assert.IsFalse(Update(0.49f));
        Assert.AreEqual(0, _cancellations.Count);
        Assert.IsTrue(Update(0.29f));
        CollectionAssert.AreEqual(new[] { true }, _cancellations);
    }

    [TestMethod]
    [DataRow(0.1f, 0.01f)]
    [DataRow(0.39f, 0.21f)]
    [DataRow(0.4f, 0.3f)]
    public void NoCamCrossedDoesNotCancel(float start, float end)
    {
        Assert.IsFalse(Update(start));
        Assert.IsFalse(Update(end));
        Assert.AreEqual(0, _cancellations.Count);
    }

    [TestMethod]
    public void CenterPlayAndOppositeSideCamDoNotCancel()
    {
        Assert.IsFalse(Update(0f));
        Assert.IsFalse(Update(0.1f));
        Assert.IsFalse(Update(-0.5f));
        Assert.AreEqual(0, _cancellations.Count);
    }

    [TestMethod]
    public void CamHalfwayBetweenCenterAndSpacingCancels()
    {
        Assert.IsFalse(Update(0.05f));
        Assert.IsFalse(Update(0.2f));
        Assert.IsTrue(Update(0.09f));
        CollectionAssert.AreEqual(new[] { true }, _cancellations);
    }

    [TestMethod]
    public void CenterIsNotACamWithOffsetPlacement()
    {
        Assert.IsFalse(Update(0f));
        Assert.IsFalse(Update(0.05f));
        Assert.IsFalse(Update(0f));
        Assert.AreEqual(0, _cancellations.Count);
    }

    [TestMethod]
    [DataRow(true, -0.1f, -0.3f, 0.3f, 0.09f)]
    [DataRow(false, 0.1f, 0.3f, -0.3f, -0.09f)]
    public void OppositeSteeringDoesNotCancelAndSignalSideReturnDoes(
        bool left,
        float oppositeStep,
        float oppositeCamCrossing,
        float signalSideOutward,
        float signalSideReturn)
    {
        Assert.IsFalse(Update(0f, left, !left));
        Assert.IsFalse(Update(oppositeStep, left, !left));
        Assert.IsFalse(Update(oppositeCamCrossing, left, !left));
        Assert.AreEqual(0, _cancellations.Count);

        Assert.IsFalse(Update(signalSideOutward, left, !left));
        Assert.IsTrue(Update(signalSideReturn, left, !left));
        CollectionAssert.AreEqual(new[] { left }, _cancellations);
    }

    [TestMethod]
    public void DeadbandFiltersJitterAndAccumulatesSmallReturnMovements()
    {
        Assert.IsFalse(Update(0.19f));
        Assert.IsFalse(Update(0.4f));
        Assert.IsFalse(Update(0.3004f));
        Assert.IsFalse(Update(0.2998f));
        Assert.IsFalse(Update(0.3003f));
        Assert.IsFalse(Update(0.3002f));
        Assert.IsTrue(Update(0.2993f));
        Assert.AreEqual(1, _cancellations.Count);
    }

    [TestMethod]
    public void DirectionChangeAndOffResetMonitoring()
    {
        Assert.IsFalse(Update(0.5f));
        Assert.IsFalse(Update(-0.5f, false, true));
        Assert.IsFalse(Update(-0.7f, false, true));
        Assert.IsFalse(Update(-0.49f, false, true));
        Assert.IsTrue(Update(-0.29f, false, true));
        Assert.IsFalse(Update(0.5f, false, false));
        Assert.IsFalse(Update(0.5f));
        Assert.IsFalse(Update(0.7f));
        Assert.IsFalse(Update(0.6f));
        Assert.IsFalse(Update(0.4f));
        Assert.IsTrue(Update(0.29f));
        CollectionAssert.AreEqual(new[] { false, true }, _cancellations);
    }

    [TestMethod]
    public void CancelAndRemovalResetMonitoring()
    {
        Assert.IsFalse(Update(0.5f));
        Assert.IsFalse(Update(0.7f));
        Assert.IsFalse(Update(0.49f));
        Assert.IsTrue(Update(0.29f));
        Assert.IsFalse(Update(0.1f));
        _action.OnActionRemoved();
        Assert.IsFalse(Update(-0.4f, false, true));
        Assert.IsFalse(Update(-0.7f, false, true));
        Assert.IsTrue(Update(-0.49f, false, true));
        Assert.AreEqual(2, _cancellations.Count);
    }

    [TestMethod]
    [DataRow(0f)]
    [DataRow(-0.2f)]
    [DataRow(1.1f)]
    [DataRow(float.NaN)]
    public void InvalidSpacingDisablesAndResetsMonitoring(float spacing)
    {
        Assert.IsFalse(Update(0.5f));
        _action.BlinkerHidePosition = spacing;
        Assert.IsFalse(Update(0f));
        _action.BlinkerHidePosition = 0.2f;
        Assert.IsFalse(Update(0f));
        Assert.IsFalse(Update(-0.1f));
        Assert.AreEqual(0, _cancellations.Count);
    }

    [TestMethod]
    public void SpacingChangeResetsMonitoring()
    {
        Assert.IsFalse(Update(0.7f));
        _action.BlinkerHidePosition = 0.3f;
        Assert.IsFalse(Update(0.2f));
        Assert.IsFalse(Update(0.4f));
        Assert.IsFalse(Update(0.3f));
        Assert.IsTrue(Update(0.1f));
    }

    [TestMethod]
    public void PlayIgnoresCamNearBlinkerStartButStillCancelsAtNextCam()
    {
        Assert.IsFalse(Update(0.101f));
        Assert.IsFalse(Update(0.3f));
        Assert.IsFalse(Update(0.09f));
        Assert.AreEqual(0, _cancellations.Count);
        Assert.IsFalse(Update(0.5f));
        Assert.IsTrue(Update(0.29f));
        Assert.AreEqual(1, _cancellations.Count);
    }

    [TestMethod]
    [DataRow(true, 0.4f, 0.2f)]
    [DataRow(false, -0.4f, -0.2f)]
    public void TurningTowardCenterFromStartCamDoesNotCancel(bool left, float start, float middle)
    {
        Assert.IsFalse(Update(start, left, !left));
        Assert.IsFalse(Update(middle, left, !left));
        Assert.IsFalse(Update(0f, left, !left));
        Assert.AreEqual(0, _cancellations.Count);
    }

    [TestMethod]
    public void ManyCamPeriodsStillRecognizeFloatingPointBoundary()
    {
        _action.BlinkerHidePosition = 0.001f;
        Assert.IsFalse(Update(-0.6f, false, true));
        Assert.IsFalse(Update(-0.6005f, false, true));
        Assert.IsFalse(Update(-0.6f, false, true));
        Assert.IsTrue(Update(-0.599f, false, true));
        Assert.AreEqual(1, _cancellations.Count);
    }

    [TestMethod]
    public void EndStopCamAndNonDivisorSpacing()
    {
        _action.BlinkerHidePosition = 1f;
        Assert.IsFalse(Update(0.4f));
        Assert.IsFalse(Update(0.8f));
        Assert.IsFalse(Update(1f));
        Assert.IsTrue(Update(0.49f));
        _action.BlinkerHidePosition = 0.3f;
        Assert.IsFalse(Update(0.8f));
        Assert.IsFalse(Update(0.9f));
        Assert.IsTrue(Update(0.7f));
    }
}
