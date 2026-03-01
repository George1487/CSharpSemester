using CSharpSemester.Lab1.Objects.ValueObjects.SpeedLimits;
using CSharpSemester.Lab1.Objects.ResultChecks;
using CSharpSemester.Lab1.Objects.ResultPasses;
using CSharpSemester.Lab1.Objects.ValueObjects.Accuracies;
using CSharpSemester.Lab1.Objects.ValueObjects.MaximumPermissibleForces;
using CSharpSemester.Lab1.Objects.ValueObjects.Weights;

namespace CSharpSemester.Lab1.Objects.Trains;

public class Train
{
    private readonly Accuracy _accuracy;

    private readonly Weight _weight;

    private double _acceleration;

    public double Speed { get; private set; }

    public MaximumPermissibleForce MaximumPermissibleForce { get; }

    public Train(Weight weight, Accuracy accuracy, double maximumPermissibleForce)
    {
        _weight = weight;
        _accuracy = accuracy;
        MaximumPermissibleForce = new MaximumPermissibleForce(maximumPermissibleForce);
        Speed = 0;
        _acceleration = 0;
    }

    public void CalculateAcceleration(double force)
    {
        _acceleration = force / _weight.Value;
    }

    public void CalculateResultSpeed()
    {
        Speed += _acceleration * _accuracy.Value;
    }

    public ResultCheckSpeedLimit CheckSpeedLimit(SpeedLimit speedLimit)
    {
        if (Speed > speedLimit.Value || Speed <= 0)
        {
            return new ResultCheckSpeedLimit.Failure(0);
        }

        return new ResultCheckSpeedLimit.Success(0);
    }

    public ResultTryToApplyForce TryToApplyForce(double force)
    {
        if (MaximumPermissibleForce.Value < double.Abs(force))
        {
            return new ResultTryToApplyForce.Failure(0);
        }

        return new ResultTryToApplyForce.Success(0);
    }

    public void ApplyImpulse(double force)
    {
        CalculateAcceleration(force);
        CalculateResultSpeed();
        CalculateAcceleration(0);
    }

    public ResultPass Move(double distance)
    {
        if (IsValidSpeed() is ResultIsValidSpeed.Failure)
        {
            return new ResultPass.Failure(0);
        }

        if (Speed <= 0)
        {
            return new ResultPass.Failure(0);
        }

        double time = distance / Speed;
        return new ResultPass.Success(time);
    }

    private ResultIsValidSpeed IsValidSpeed()
    {
        if (Speed <= 0)
        {
            return new ResultIsValidSpeed.Failure(0);
        }

        return new ResultIsValidSpeed.Success(0);
    }
}