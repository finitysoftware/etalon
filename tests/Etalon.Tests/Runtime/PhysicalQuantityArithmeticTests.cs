using Etalon.Quantities;

namespace Etalon.Tests.Runtime;

[TestFixture]
public class PhysicalQuantityArithmeticTests
{
    [Test]
    public void Addition_AddsTheValues()
    {
        var first = new PhysicalQuantity(3, PhysicalQuantityType.Voltage);
        var second = new PhysicalQuantity(2, PhysicalQuantityType.Voltage);

        var sum = first + second;

        Assert.That(sum.Value, Is.EqualTo(5.0));
    }

    [Test]
    public void Addition_KeepsTheType()
    {
        var first = new PhysicalQuantity(3, PhysicalQuantityType.Voltage);
        var second = new PhysicalQuantity(2, PhysicalQuantityType.Voltage);

        var sum = first + second;

        Assert.That(sum.Type, Is.EqualTo(PhysicalQuantityType.Voltage));
    }

    [Test]
    public void Addition_AcceptsAnotherQuantityOfTheSameDimension()
    {
        var pressure = new PhysicalQuantity(100, PhysicalQuantityType.Pressure);
        var stress = new PhysicalQuantity(200, PhysicalQuantityType.Stress);

        var sum = pressure + stress;

        Assert.That(sum.Value, Is.EqualTo(300.0));
    }

    [Test]
    public void Addition_ThrowsForAnotherKindOfTheSameDimension()
    {
        var frequency = new PhysicalQuantity(1, PhysicalQuantityType.Frequency);
        var angularVelocity = new PhysicalQuantity(1, PhysicalQuantityType.AngularVelocity);

        var add = () => frequency + angularVelocity;

        Assert.That(add, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot add Frequency and AngularVelocity: they share their units but are different kinds of quantity."));
    }

    [TestCase(PhysicalQuantityType.Power, PhysicalQuantityType.RadiantIntensity)]
    [TestCase(PhysicalQuantityType.PowerPerArea, PhysicalQuantityType.Radiance)]
    [TestCase(PhysicalQuantityType.Illuminance, PhysicalQuantityType.Luminance)]
    public void Addition_ThrowsForAQuantityAndTheSameOverASolidAngle(
        PhysicalQuantityType whole, PhysicalQuantityType perSteradian)
    {
        var add = () => new PhysicalQuantity(10, whole) + new PhysicalQuantity(1, perSteradian);

        Assert.That(add, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            $"Cannot add {whole} and {perSteradian}: they share their units but are different kinds of quantity."));
    }

    [Test]
    public void Subtraction_ThrowsForAnotherKindOfTheSameDimension()
    {
        var angle = new PhysicalQuantity(1, PhysicalQuantityType.Angle);
        var ratio = new PhysicalQuantity(1, PhysicalQuantityType.Ratio);

        var subtract = () => angle - ratio;

        Assert.That(subtract, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot subtract Ratio from Angle: they share their units but are different kinds of quantity."));
    }

    [Test]
    public void Addition_AcceptsAPlainNumberForAnyKind()
    {
        var angle = new PhysicalQuantity(1, PhysicalQuantityType.Angle);
        var number = new PhysicalQuantity(0.5, PhysicalQuantityType.Dimensionless);

        var sum = angle + number;

        Assert.That((sum.Value, sum.Type), Is.EqualTo((1.5, PhysicalQuantityType.Angle)));
    }

    [Test]
    public void Addition_TakesTheNameOfTheOperandThatHasOne()
    {
        var number = new PhysicalQuantity(0.5, PhysicalQuantityType.Dimensionless);
        var angle = new PhysicalQuantity(1, PhysicalQuantityType.Angle);
        var perSecond = new PhysicalQuantity(2, PhysicalQuantityType.Time, exponent: -1);
        var angularVelocity = new PhysicalQuantity(3, PhysicalQuantityType.AngularVelocity);

        var angleSum = number + angle;
        var angularVelocitySum = perSecond + angularVelocity;

        Assert.Multiple(() =>
        {
            Assert.That((angleSum.Value, angleSum.Type, angleSum.Exponent), Is.EqualTo((1.5, PhysicalQuantityType.Angle, 1)));
            Assert.That((angularVelocitySum.Value, angularVelocitySum.Type, angularVelocitySum.Exponent),
                Is.EqualTo((5.0, PhysicalQuantityType.AngularVelocity, 1)));
        });
    }

    [Test]
    public void Addition_ThrowsForAnotherDimension()
    {
        var voltage = new PhysicalQuantity(5, PhysicalQuantityType.Voltage);
        var force = new PhysicalQuantity(10, PhysicalQuantityType.Force);

        var add = () => voltage + force;

        Assert.That(add, Throws.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void Addition_KeepsTheExponentOfEqualPowers()
    {
        var first = new PhysicalQuantity(3, PhysicalQuantityType.Power, exponent: 5);
        var second = new PhysicalQuantity(2, PhysicalQuantityType.Power, exponent: 5);

        var sum = first + second;

        Assert.That(sum.Exponent, Is.EqualTo(5));
    }

    [Test]
    public void Addition_ThrowsForDifferentPowersOfOneType()
    {
        var first = new PhysicalQuantity(3, PhysicalQuantityType.Power, exponent: 5);
        var second = new PhysicalQuantity(2, PhysicalQuantityType.Power, exponent: 3);

        var add = () => first + second;

        Assert.That(add, Throws.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void Subtraction_SubtractsTheValues()
    {
        var first = new PhysicalQuantity(10, PhysicalQuantityType.Force);
        var second = new PhysicalQuantity(3, PhysicalQuantityType.Force);

        var difference = first - second;

        Assert.That(difference.Value, Is.EqualTo(7.0));
    }

    [Test]
    public void Subtraction_KeepsTheTypeAndTheExponent()
    {
        var first = new PhysicalQuantity(10, PhysicalQuantityType.Power, exponent: 5);
        var second = new PhysicalQuantity(3, PhysicalQuantityType.Power, exponent: 5);

        var difference = first - second;

        Assert.That((difference.Type, difference.Exponent), Is.EqualTo((PhysicalQuantityType.Power, 5)));
    }

    [Test]
    public void SumAndDifference_ThrowForAPowerOfOneKindAndAQuantityOfAnotherKind()
    {
        var angularVelocity = new PhysicalQuantity(2, PhysicalQuantityType.AngularVelocity);
        var squared = angularVelocity * angularVelocity;
        var drift = new PhysicalQuantity(1, PhysicalQuantityType.FrequencyDrift);

        var add = () => squared + drift;
        var subtract = () => drift - squared;
        var compare = () => squared.CompareTo(drift);

        Assert.Multiple(() =>
        {
            Assert.That(add, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
                "Cannot add AngularVelocity^2 and FrequencyDrift: they share their units but are different kinds of quantity."));
            Assert.That(subtract, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
                "Cannot subtract AngularVelocity^2 from FrequencyDrift: they share their units but are different kinds of quantity."));
            Assert.That(compare, Throws.TypeOf<InvalidOperationException>());
        });
    }

    [Test]
    public void Subtraction_TakesTheNameOfTheOperandThatHasOne()
    {
        var perSecond = new PhysicalQuantity(5, PhysicalQuantityType.Time, exponent: -1);
        var angularVelocity = new PhysicalQuantity(3, PhysicalQuantityType.AngularVelocity);

        var difference = perSecond - angularVelocity;

        Assert.That((difference.Value, difference.Type, difference.Exponent), Is.EqualTo((2.0, PhysicalQuantityType.AngularVelocity, 1)));
    }

    [Test]
    public void Negation_FlipsTheSign()
    {
        var voltage = new PhysicalQuantity(5, PhysicalQuantityType.Voltage);

        var negated = -voltage;

        Assert.That(negated.Value, Is.EqualTo(-5.0));
    }

    [Test]
    public void Negation_KeepsTheTypeAndTheExponent()
    {
        var power = new PhysicalQuantity(5, PhysicalQuantityType.Power, exponent: 5);

        var negated = -power;

        Assert.That((negated.Type, negated.Exponent), Is.EqualTo((PhysicalQuantityType.Power, 5)));
    }

    [Test]
    public void MultiplicationByANumber_ScalesTheValue()
    {
        var force = new PhysicalQuantity(5, PhysicalQuantityType.Force);

        var scaled = force * 3.0;
        var reversed = 3.0 * force;

        Assert.Multiple(() =>
        {
            Assert.That(scaled.Value, Is.EqualTo(15.0));
            Assert.That(reversed.Value, Is.EqualTo(15.0));
        });
    }

    [Test]
    public void MultiplicationByANumber_KeepsTheTypeAndTheExponent()
    {
        var power = new PhysicalQuantity(5, PhysicalQuantityType.Power, exponent: 5);

        var scaled = power * 3.0;

        Assert.That((scaled.Type, scaled.Exponent), Is.EqualTo((PhysicalQuantityType.Power, 5)));
    }

    [Test]
    public void DivisionByANumber_ScalesTheValue()
    {
        var force = new PhysicalQuantity(30, PhysicalQuantityType.Force);

        var scaled = force / 3.0;

        Assert.That(scaled.Value, Is.EqualTo(10.0));
    }

    [Test]
    public void DivisionByANumber_KeepsTheTypeAndTheExponent()
    {
        var power = new PhysicalQuantity(30, PhysicalQuantityType.Power, exponent: 5);

        var scaled = power / 3.0;

        Assert.That((scaled.Type, scaled.Exponent), Is.EqualTo((PhysicalQuantityType.Power, 5)));
    }

    [Test]
    public void Product_MultipliesTheValues()
    {
        var mass = new PhysicalQuantity(10, PhysicalQuantityType.Mass);
        var acceleration = new PhysicalQuantity(2, PhysicalQuantityType.Acceleration);

        var product = mass * acceleration;

        Assert.That(product.Value, Is.EqualTo(20.0));
    }

    [Test]
    public void Product_IsTheTypeOfItsDimension()
    {
        var mass = new PhysicalQuantity(10, PhysicalQuantityType.Mass);
        var acceleration = new PhysicalQuantity(2, PhysicalQuantityType.Acceleration);

        var product = mass * acceleration;

        Assert.That((product.Type, product.Exponent), Is.EqualTo((PhysicalQuantityType.Force, 1)));
    }

    [Test]
    public void ProductOfAQuantityWithItself_IsTheTypeOfTheSquare()
    {
        var first = new PhysicalQuantity(5, PhysicalQuantityType.Length);
        var second = new PhysicalQuantity(4, PhysicalQuantityType.Length);

        var product = first * second;

        Assert.That((product.Type, product.Exponent), Is.EqualTo((PhysicalQuantityType.Area, 1)));
    }

    [Test]
    public void ProductWithANegativePower_IsTheQuotientByThatQuantity()
    {
        var length = new PhysicalQuantity(6, PhysicalQuantityType.Length);
        var perTime = new PhysicalQuantity(2, PhysicalQuantityType.Time, exponent: -1);

        var product = length * perTime;
        var reversed = perTime * length;

        Assert.Multiple(() =>
        {
            Assert.That((product.Value, product.Type, product.Exponent), Is.EqualTo((12.0, PhysicalQuantityType.Velocity, 1)));
            Assert.That((reversed.Value, reversed.Type, reversed.Exponent), Is.EqualTo((12.0, PhysicalQuantityType.Velocity, 1)));
        });
    }

    [Test]
    public void ProductWithoutAType_IsAPowerOfATypeThatHasOne()
    {
        var first = new PhysicalQuantity(2, PhysicalQuantityType.Power);
        var second = new PhysicalQuantity(3, PhysicalQuantityType.Power);

        var product = first * second;

        Assert.That((product.Type, product.Exponent), Is.EqualTo((PhysicalQuantityType.Power, 2)));
    }

    [TestCase(PhysicalQuantityType.AngularVelocity)]
    [TestCase(PhysicalQuantityType.LuminousFlux)]
    [TestCase(PhysicalQuantityType.PhysicalAction)]
    public void ProductOfAQuantityWithItself_KeepsItsKindInThePower(PhysicalQuantityType type)
    {
        var first = new PhysicalQuantity(2, type);
        var second = new PhysicalQuantity(3, type);

        var product = first * second;

        Assert.That((product.Value, product.Type, product.Exponent), Is.EqualTo((6.0, type, 2)));
    }

    [Test]
    public void QuotientOfASquareByItsQuantity_IsThatQuantityAndNotAnotherKindWithItsUnits()
    {
        var action = new PhysicalQuantity(2, PhysicalQuantityType.PhysicalAction);

        var quotient = (action * action) / action;

        Assert.That((quotient.Value, quotient.Type, quotient.Exponent), Is.EqualTo((2.0, PhysicalQuantityType.PhysicalAction, 1)));
    }

    [Test]
    public void QuotientOfASquareByAnotherKindWithItsUnits_ThrowsBecauseBothOperandsHaveTheUnitsOfTheResult()
    {
        var squaredAction = new PhysicalQuantity(4, PhysicalQuantityType.PhysicalAction, exponent: 2);
        var angularMomentum = new PhysicalQuantity(2, PhysicalQuantityType.AngularMomentum);

        var divide = () => squaredAction / angularMomentum;

        Assert.That(divide, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot divide PhysicalAction^2 and AngularMomentum: the result has the units of AngularMomentum and PhysicalAction, " +
            "which are different kinds of quantity, and no formula says which it is."));
    }

    [Test]
    public void OneOverAPressureOrAModulus_StaysAPowerOfIt_BecauseNoQuantityIsNamedByThoseUnits(
        [Values(PhysicalQuantityType.Pressure, PhysicalQuantityType.Stress, PhysicalQuantityType.YoungModulus,
            PhysicalQuantityType.ShearModulus, PhysicalQuantityType.BulkModulus)] PhysicalQuantityType type)
    {
        var one = new PhysicalQuantity(1, PhysicalQuantityType.Dimensionless);
        var modulus = new PhysicalQuantity(4, type);

        var reciprocal = one / modulus;

        Assert.That((reciprocal.Type, reciprocal.Exponent, reciprocal.Value), Is.EqualTo((type, -1, 0.25)));
    }

    [Test]
    public void QuotientOfAVoltageSquaredAndAResistance_IsAPowerAndNotOneOverASolidAngle()
    {
        var squaredVoltage = new PhysicalQuantity(100, PhysicalQuantityType.Voltage, exponent: 2);
        var resistance = new PhysicalQuantity(50, PhysicalQuantityType.Resistance);

        var power = squaredVoltage / resistance;

        Assert.Multiple(() =>
        {
            Assert.That(power.Type, Is.EqualTo(PhysicalQuantityType.Power));
            Assert.That(power.Exponent, Is.EqualTo(1));
            Assert.That(power.Value, Is.EqualTo(2.0));
        });
    }

    [Test]
    public void ProductOfARadiantIntensityAndATime_ThrowsBecauseAnEnergyWouldForgetTheSolidAngle()
    {
        var radiantIntensity = new PhysicalQuantity(2, PhysicalQuantityType.RadiantIntensity);
        var time = new PhysicalQuantity(3, PhysicalQuantityType.Time);

        var multiply = () => radiantIntensity * time;

        Assert.That(multiply, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot multiply RadiantIntensity and Time: no formula is stated for them, " +
            "and RadiantIntensity is a kind of quantity of its own, which a result named by its units would forget."));
    }

    [Test]
    public void ProductWithTheUnitsOfAPowerOfTwoKinds_ThrowsWhereNoOtherPowerHasThoseUnits()
    {
        var squaredWork = new PhysicalQuantity(2, PhysicalQuantityType.Work, exponent: 2);
        var squaredTime = new PhysicalQuantity(3, PhysicalQuantityType.Time, exponent: 2);

        var multiply = () => squaredWork * squaredTime;

        Assert.That(multiply, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot multiply Work^2 and Time^2: no quantity, and no power of one, names the units kg²·m⁴·s⁻²."));
    }

    [Test]
    public void ProductWithAPower_TakesNoNameFromARuleWithOtherUnits()
    {
        var mass = new PhysicalQuantity(2, PhysicalQuantityType.Mass);
        var velocitySquared = new PhysicalQuantity(9, PhysicalQuantityType.Velocity, exponent: 2);

        var product = mass * velocitySquared;

        Assert.That((product.Type, product.Exponent), Is.EqualTo((PhysicalQuantityType.Energy, 1)));
    }

    [Test]
    public void Quotient_DividesTheValues()
    {
        var voltage = new PhysicalQuantity(12, PhysicalQuantityType.Voltage);
        var resistance = new PhysicalQuantity(6, PhysicalQuantityType.Resistance);

        var quotient = voltage / resistance;

        Assert.That(quotient.Value, Is.EqualTo(2.0));
    }

    [Test]
    public void Quotient_IsTheTypeOfItsDimension()
    {
        var voltage = new PhysicalQuantity(12, PhysicalQuantityType.Voltage);
        var resistance = new PhysicalQuantity(6, PhysicalQuantityType.Resistance);

        var quotient = voltage / resistance;

        Assert.That((quotient.Type, quotient.Exponent), Is.EqualTo((PhysicalQuantityType.Current, 1)));
    }

    [Test]
    public void QuotientOfPowers_SubtractsTheExponents()
    {
        var dividend = new PhysicalQuantity(2, PhysicalQuantityType.Power, exponent: 99);
        var divisor = new PhysicalQuantity(2, PhysicalQuantityType.Power, exponent: 98);

        var quotient = dividend / divisor;

        Assert.That((quotient.Type, quotient.Exponent), Is.EqualTo((PhysicalQuantityType.Power, 1)));
    }

    [Test]
    public void QuotientOfPowers_KeepsAnExponentThatNoTypeHas()
    {
        var dividend = new PhysicalQuantity(8, PhysicalQuantityType.Power, exponent: 99);
        var divisor = new PhysicalQuantity(2, PhysicalQuantityType.Power, exponent: 97);

        var quotient = dividend / divisor;

        Assert.That((quotient.Type, quotient.Exponent), Is.EqualTo((PhysicalQuantityType.Power, 2)));
    }

    [Test]
    public void QuotientOfAPower_TakesNoNameFromARuleWithOtherUnits()
    {
        var area = new PhysicalQuantity(6, PhysicalQuantityType.Length, exponent: 2);
        var length = new PhysicalQuantity(2, PhysicalQuantityType.Length);

        var quotient = area / length;

        Assert.That((quotient.Type, quotient.Exponent), Is.EqualTo((PhysicalQuantityType.Length, 1)));
    }

    [Test]
    public void RatioOfTwoValues_IsDimensionless()
    {
        var first = new PhysicalQuantity(10, PhysicalQuantityType.Voltage);
        var second = new PhysicalQuantity(5, PhysicalQuantityType.Voltage);

        var ratio = first / second;

        Assert.That((ratio.Type, ratio.Exponent), Is.EqualTo((PhysicalQuantityType.Dimensionless, 1)));
    }

    [Test]
    public void RatioOfTwoRatios_IsDimensionless()
    {
        var first = new PhysicalQuantity(10, PhysicalQuantityType.Ratio);
        var second = new PhysicalQuantity(5, PhysicalQuantityType.Ratio);

        var ratio = first / second;

        Assert.That((ratio.Type, ratio.Exponent), Is.EqualTo((PhysicalQuantityType.Dimensionless, 1)));
    }

    [Test]
    public void ProductOfTwoRatios_IsARatio()
    {
        var first = new PhysicalQuantity(2, PhysicalQuantityType.Ratio);
        var second = new PhysicalQuantity(5, PhysicalQuantityType.Ratio);

        var product = first * second;

        Assert.That((product.Value, product.Type), Is.EqualTo((10.0, PhysicalQuantityType.Ratio)));
    }

    [Test]
    public void ProductOfAnAngleAndARatio_IsAnAngle()
    {
        var angle = new PhysicalQuantity(10, PhysicalQuantityType.Angle);
        var ratio = new PhysicalQuantity(0.5, PhysicalQuantityType.Ratio);

        var product = angle * ratio;
        var reversed = ratio * angle;

        Assert.Multiple(() =>
        {
            Assert.That(product.Type, Is.EqualTo(PhysicalQuantityType.Angle));
            Assert.That(reversed.Type, Is.EqualTo(PhysicalQuantityType.Angle));
        });
    }

    [Test]
    public void QuotientOfAnAngleByARatio_IsAnAngle()
    {
        var angle = new PhysicalQuantity(10, PhysicalQuantityType.Angle);
        var ratio = new PhysicalQuantity(0.5, PhysicalQuantityType.Ratio);

        var quotient = angle / ratio;

        Assert.That(quotient.Type, Is.EqualTo(PhysicalQuantityType.Angle));
    }

    [Test]
    public void ProductWithARatio_KeepsTheTypeOfTheQuantity()
    {
        var heat = new PhysicalQuantity(10, PhysicalQuantityType.Heat);
        var ratio = new PhysicalQuantity(0.5, PhysicalQuantityType.Ratio);

        var product = heat * ratio;
        var reversed = ratio * heat;

        Assert.Multiple(() =>
        {
            Assert.That(product.Type, Is.EqualTo(PhysicalQuantityType.Heat));
            Assert.That(reversed.Type, Is.EqualTo(PhysicalQuantityType.Heat));
        });
    }

    [Test]
    public void QuotientByARatio_KeepsTheTypeOfTheQuantity()
    {
        var heat = new PhysicalQuantity(10, PhysicalQuantityType.Heat);
        var ratio = new PhysicalQuantity(0.5, PhysicalQuantityType.Ratio);

        var quotient = heat / ratio;

        Assert.That(quotient.Type, Is.EqualTo(PhysicalQuantityType.Heat));
    }

    [TestCase(PhysicalQuantityType.Angle)]
    [TestCase(PhysicalQuantityType.Ratio)]
    public void ProductWithANumber_KeepsTheAngleOrTheRatio(PhysicalQuantityType type)
    {
        var quantity = new PhysicalQuantity(10, type);
        var number = new PhysicalQuantity(0.5, PhysicalQuantityType.Dimensionless);

        var product = quantity * number;
        var reversed = number * quantity;

        Assert.Multiple(() =>
        {
            Assert.That((product.Value, product.Type), Is.EqualTo((5.0, type)));
            Assert.That((reversed.Value, reversed.Type), Is.EqualTo((5.0, type)));
        });
    }

    [TestCase(PhysicalQuantityType.Angle)]
    [TestCase(PhysicalQuantityType.Ratio)]
    public void QuotientByANumber_KeepsTheAngleOrTheRatio(PhysicalQuantityType type)
    {
        var quantity = new PhysicalQuantity(10, type);
        var number = new PhysicalQuantity(0.5, PhysicalQuantityType.Dimensionless);

        var quotient = quantity / number;

        Assert.That((quotient.Value, quotient.Type), Is.EqualTo((20.0, type)));
    }

    [TestCase(PhysicalQuantityType.Time)]
    [TestCase(PhysicalQuantityType.Length)]
    public void ProductWithANumber_KeepsAQuantityThatANumberOverAnotherIs(PhysicalQuantityType type)
    {
        var number = new PhysicalQuantity(2, PhysicalQuantityType.Dimensionless);
        var quantity = new PhysicalQuantity(10, type);

        var product = number * quantity;
        var reversed = quantity * number;

        Assert.Multiple(() =>
        {
            Assert.That((product.Value, product.Type, product.Exponent), Is.EqualTo((20.0, type, 1)));
            Assert.That((reversed.Value, reversed.Type, reversed.Exponent), Is.EqualTo((20.0, type, 1)));
        });
    }

    [Test]
    public void QuotientOfANumberByAnAngle_ThrowsBecauseAPlainNumberWouldForgetTheAngle()
    {
        var number = new PhysicalQuantity(1, PhysicalQuantityType.Dimensionless);
        var angle = new PhysicalQuantity(2, PhysicalQuantityType.Angle);

        var divide = () => number / angle;

        Assert.That(divide, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot divide Dimensionless and Angle: the units cancel, but Angle is a kind of quantity of its own " +
            "and no formula says what is left of it."));
    }

    [TestCase(PhysicalQuantityType.Angle, PhysicalQuantityType.Angle, DimensionalOp.Multiply)]
    [TestCase(PhysicalQuantityType.Ratio, PhysicalQuantityType.Angle, DimensionalOp.Divide)]
    [TestCase(PhysicalQuantityType.AngularVelocity, PhysicalQuantityType.Frequency, DimensionalOp.Divide)]
    [TestCase(PhysicalQuantityType.PhysicalAction, PhysicalQuantityType.AngularMomentum, DimensionalOp.Divide)]
    public void OperationWhoseUnitsCancel_ThrowsWhereAKindWouldBeLeftAsAPlainNumber(PhysicalQuantityType left, PhysicalQuantityType right, DimensionalOp op)
    {
        var first = new PhysicalQuantity(4, left);
        var second = new PhysicalQuantity(2, right);

        var operate = () => op == DimensionalOp.Multiply ? first * second : first / second;

        Assert.That(operate, Throws.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void QuotientOfAnAngleByAnAngle_IsANumber()
    {
        var first = new PhysicalQuantity(4, PhysicalQuantityType.Angle);
        var second = new PhysicalQuantity(2, PhysicalQuantityType.Angle);

        var quotient = first / second;

        Assert.That((quotient.Value, quotient.Type), Is.EqualTo((2.0, PhysicalQuantityType.Dimensionless)));
    }

    [TestCase(PhysicalQuantityType.Force, DimensionalOp.Multiply, PhysicalQuantityType.Angle)]
    [TestCase(PhysicalQuantityType.Angle, DimensionalOp.Multiply, PhysicalQuantityType.Force)]
    [TestCase(PhysicalQuantityType.Force, DimensionalOp.Divide, PhysicalQuantityType.Angle)]
    [TestCase(PhysicalQuantityType.Angle, DimensionalOp.Divide, PhysicalQuantityType.Resistance)]
    [TestCase(PhysicalQuantityType.Force, DimensionalOp.Multiply, PhysicalQuantityType.SolidAngle)]
    public void OperationWithAnAngleAndNoFormula_ThrowsBecauseAnAngleIsNoNumberThatScales(PhysicalQuantityType left, DimensionalOp op, PhysicalQuantityType right)
    {
        var first = new PhysicalQuantity(4, left);
        var second = new PhysicalQuantity(2, right);

        var operate = () => op == DimensionalOp.Multiply ? first * second : first / second;

        Assert.That(operate, Throws.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void QuotientOfAForceByAnAngle_SaysThatAnAngleIsAKindOfItsOwn()
    {
        var force = new PhysicalQuantity(4, PhysicalQuantityType.Force);
        var angle = new PhysicalQuantity(2, PhysicalQuantityType.Angle);

        var divide = () => force / angle;

        Assert.That(divide, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot divide Force and Angle: no formula is stated for them, and Angle is a kind of quantity of its own, " +
            "not a number that scales a Force."));
    }

    [Test]
    public void Product_ThrowsWhereTheFormulaIsStatedForTheOtherSideOfAConversion()
    {
        var inductance = new PhysicalQuantity(1, PhysicalQuantityType.Inductance);
        var frequency = new PhysicalQuantity(50, PhysicalQuantityType.Frequency);

        var multiply = () => inductance * frequency;
        var reversed = () => frequency * inductance;

        Assert.Multiple(() =>
        {
            Assert.That(multiply, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
                "Cannot multiply Inductance and Frequency: the formula is stated for AngularVelocity, " +
                "and a Frequency is not the same number. Convert it first."));
            Assert.That(reversed, Throws.TypeOf<InvalidOperationException>());
        });
    }

    [Test]
    public void Product_ThrowsForAnAngularVelocityWhereTheFormulaIsStatedForAFrequency()
    {
        var energy = new PhysicalQuantity(10, PhysicalQuantityType.Energy);
        var angularVelocity = new PhysicalQuantity(5, PhysicalQuantityType.AngularVelocity);

        var multiply = () => energy * angularVelocity;

        Assert.That(multiply, Throws.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void Quotient_ThrowsWhereTheFormulaIsStatedForTheOtherSideOfAConversion()
    {
        var reactance = new PhysicalQuantity(10, PhysicalQuantityType.Reactance);
        var frequency = new PhysicalQuantity(50, PhysicalQuantityType.Frequency);

        var divide = () => reactance / frequency;

        Assert.That(divide, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot divide Reactance and Frequency: the formula is stated for AngularVelocity, " +
            "and a Frequency is not the same number. Convert it first."));
    }

    [Test]
    public void Quotient_ThrowsForAFrequencyOverWhatDividesAnAngularVelocity()
    {
        var frequency = new PhysicalQuantity(50, PhysicalQuantityType.Frequency);
        var angularAcceleration = new PhysicalQuantity(10, PhysicalQuantityType.AngularAcceleration);

        var divide = () => frequency / angularAcceleration;

        Assert.That(divide, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot divide Frequency and AngularAcceleration: the formula is stated for AngularVelocity, " +
            "and a Frequency is not the same number. Convert it first."));
    }

    [Test]
    public void Product_ThrowsForARelabelledFrequencyWhereTheFormulaIsStatedForAnAngularVelocity()
    {
        var inductance = new PhysicalQuantity(1, PhysicalQuantityType.Inductance);
        var decayConstant = new PhysicalQuantity(50, PhysicalQuantityType.Frequency).As(PhysicalQuantityType.DecayConstant);

        var multiply = () => inductance * decayConstant;
        var reversed = () => decayConstant * inductance;

        Assert.Multiple(() =>
        {
            Assert.That(multiply, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
                "Cannot multiply Inductance and DecayConstant: the formula is stated for AngularVelocity, " +
                "and a DecayConstant, which is a Frequency under another name, is not the same number. " +
                "Relabel it as a Frequency and convert that."));
            Assert.That(reversed, Throws.TypeOf<InvalidOperationException>());
        });
    }

    [Test]
    public void QuotientOfANumberByAnAngularVelocity_ThrowsBecauseTheReciprocalIsStatedForAFrequency()
    {
        var number = new PhysicalQuantity(1, PhysicalQuantityType.Dimensionless);
        var angularVelocity = new PhysicalQuantity(2, PhysicalQuantityType.AngularVelocity);

        var divide = () => number / angularVelocity;

        Assert.That(divide, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot divide Dimensionless and AngularVelocity: the formula is stated for Frequency, " +
            "and an AngularVelocity is not the same number. Convert it first."));
    }

    [TestCase(PhysicalQuantityType.AngularVelocity, "Frequency")]
    [TestCase(PhysicalQuantityType.AngularWavenumber, "Wavenumber")]
    public void QuotientOfARatioByAnAngularQuantity_ThrowsAsTheQuotientOfANumberDoes(PhysicalQuantityType angular, string statedFor)
    {
        var ratio = new PhysicalQuantity(1, PhysicalQuantityType.Ratio);
        var quantity = new PhysicalQuantity(2, angular);

        var divide = () => ratio / quantity;

        Assert.That(divide, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            $"Cannot divide Ratio and {angular}: the formula is stated for {statedFor}, " +
            $"and an {angular} is not the same number. Convert it first."));
    }

    [Test]
    public void Refusal_NamesTheOtherOperandWithThePowerItWasWrittenTo()
    {
        var squaredMass = new PhysicalQuantity(4, PhysicalQuantityType.Mass, exponent: 2);
        var angle = new PhysicalQuantity(1, PhysicalQuantityType.Angle);

        var multiply = () => squaredMass * angle;

        Assert.That(multiply, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot multiply Mass^2 and Angle: no formula is stated for them, and Angle is a kind of quantity of its own, " +
            "not a number that scales a Mass^2."));
    }

    [Test]
    public void Refusal_SaysThatAFormulaIsStatedWhereItDoesNotHoldForAPower()
    {
        var angle = new PhysicalQuantity(1, PhysicalQuantityType.Angle);
        var perSecond = new PhysicalQuantity(2, PhysicalQuantityType.Time, exponent: -1);

        var multiply = () => angle * perSecond;

        Assert.That(multiply, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot multiply Angle and Time^-1: the formula is stated for Angle over Time, not for a power of either, " +
            "and Angle is a kind of quantity of its own, not a number that scales a Time^-1."));
    }

    [Test]
    public void ProductOfThree_IsNoOtherKindHoweverItIsGrouped()
    {
        var frequency = new PhysicalQuantity(50, PhysicalQuantityType.Frequency);
        var resistance = new PhysicalQuantity(10, PhysicalQuantityType.Resistance);
        var conductance = new PhysicalQuantity(0.1, PhysicalQuantityType.Conductance);

        var fromTheLeft = (frequency * resistance) * conductance;
        var fromTheRight = frequency * (resistance * conductance);

        Assert.Multiple(() =>
        {
            Assert.That((fromTheRight.Value, fromTheRight.Type, fromTheRight.Exponent), Is.EqualTo((50.0, PhysicalQuantityType.Frequency, 1)));
            Assert.That((fromTheLeft.Value, fromTheLeft.Type, fromTheLeft.Exponent), Is.EqualTo((50.0, PhysicalQuantityType.Time, -1)));
            Assert.That((frequency + fromTheLeft).Type, Is.EqualTo(PhysicalQuantityType.Frequency));
        });
    }

    [Test]
    public void ProductWithANegativePower_DoesNotChooseBetweenTwoKinds()
    {
        var acceleration = new PhysicalQuantity(6, PhysicalQuantityType.Acceleration);
        var velocity = new PhysicalQuantity(2, PhysicalQuantityType.Velocity);
        var perVelocity = new PhysicalQuantity(0.5, PhysicalQuantityType.Velocity, exponent: -1);

        var quotient = acceleration / velocity;
        var product = acceleration * perVelocity;
        var reversed = perVelocity * acceleration;

        Assert.Multiple(() =>
        {
            Assert.That((quotient.Type, quotient.Exponent), Is.EqualTo((PhysicalQuantityType.AngularVelocity, 1)));
            Assert.That((product.Value, product.Type, product.Exponent), Is.EqualTo((3.0, PhysicalQuantityType.Time, -1)));
            Assert.That((reversed.Value, reversed.Type, reversed.Exponent), Is.EqualTo((3.0, PhysicalQuantityType.Time, -1)));
        });
    }

    [Test]
    public void Product_ThrowsWhereAnExponentLeavesTheRangeOfAnInt()
    {
        var largest = new PhysicalQuantity(1, PhysicalQuantityType.Length, exponent: int.MaxValue);
        var length = new PhysicalQuantity(1, PhysicalQuantityType.Length);

        var multiply = () => largest * length;

        Assert.That(multiply, Throws.TypeOf<OverflowException>());
    }

    [Test]
    public void Quotient_ThrowsWhereAnExponentLeavesTheRangeOfAnInt()
    {
        var smallest = new PhysicalQuantity(1, PhysicalQuantityType.Length, exponent: int.MinValue);
        var length = new PhysicalQuantity(1, PhysicalQuantityType.Length);

        var divide = () => smallest / length;

        Assert.That(divide, Throws.TypeOf<OverflowException>());
    }

    [Test]
    public void ProductWithTheSmallestExponent_ThrowsInsteadOfRecursing()
    {
        var smallest = new PhysicalQuantity(1, PhysicalQuantityType.Time, exponent: int.MinValue);
        var time = new PhysicalQuantity(1, PhysicalQuantityType.Time);

        var multiply = () => smallest * time;
        var reversed = () => time * smallest;

        Assert.Multiple(() =>
        {
            Assert.That(multiply, Throws.TypeOf<OverflowException>());
            Assert.That(reversed, Throws.TypeOf<OverflowException>());
        });
    }

    [Test]
    public void QuotientOfAnAngleByALength_ThrowsBecauseItIsAsMuchACurvatureAsAnAngularWavenumber()
    {
        var angle = new PhysicalQuantity(6, PhysicalQuantityType.Angle);
        var length = new PhysicalQuantity(2, PhysicalQuantityType.Length);

        var divide = () => angle / length;

        Assert.That(divide, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot divide Angle and Length: one formula makes it AngularWavenumber and another Curvature, " +
            "and the operands do not say which."));
    }

    [TestCase(PhysicalQuantityType.AngularVelocity, DimensionalOp.Multiply, PhysicalQuantityType.Mass, "multiply", "AngularVelocity")]
    [TestCase(PhysicalQuantityType.Mass, DimensionalOp.Multiply, PhysicalQuantityType.AngularVelocity, "multiply", "AngularVelocity")]
    [TestCase(PhysicalQuantityType.Force, DimensionalOp.Divide, PhysicalQuantityType.AngularWavenumber, "divide", "AngularWavenumber")]
    [TestCase(PhysicalQuantityType.Area, DimensionalOp.Multiply, PhysicalQuantityType.Curvature, "multiply", "Curvature")]
    [TestCase(PhysicalQuantityType.AngularVelocity, DimensionalOp.Multiply, PhysicalQuantityType.Heat, "multiply", "AngularVelocity")]
    [TestCase(PhysicalQuantityType.AngularVelocity, DimensionalOp.Multiply, PhysicalQuantityType.Work, "multiply", "AngularVelocity")]
    public void ProductOrQuotient_ThrowsWhereItsUnitsWouldGiveAKindTheNameOfAnotherQuantity(
        PhysicalQuantityType left, DimensionalOp op, PhysicalQuantityType right, string operation, string kind)
    {
        var first = new PhysicalQuantity(10, left);
        var second = new PhysicalQuantity(2, right);

        var resolve = () => op == DimensionalOp.Multiply ? first * second : first / second;

        Assert.That(resolve, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            $"Cannot {operation} {left} and {right}: no formula is stated for them, and {kind} is a kind of quantity " +
            "of its own, which a result named by its units would forget."));
    }

    [Test]
    public void QuotientOfANumberByATime_IsAPerSecondOfNoKind()
    {
        var number = new PhysicalQuantity(1, PhysicalQuantityType.Dimensionless);
        var time = new PhysicalQuantity(0.5, PhysicalQuantityType.Time);

        var reciprocal = number / time;

        Assert.That((reciprocal.Value, reciprocal.Type, reciprocal.Exponent), Is.EqualTo((2.0, PhysicalQuantityType.Time, -1)));
    }

    [Test]
    public void Quotient_ThrowsForATimeWhereTheProductIsStatedForAnAngularVelocity()
    {
        var torque = new PhysicalQuantity(2, PhysicalQuantityType.Torque);
        var period = new PhysicalQuantity(0.02, PhysicalQuantityType.Time);

        var divide = () => torque / period;

        Assert.That(divide, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot divide Torque and Time: the formula is stated for AngularVelocity, " +
            "and a Time does not say whether it stands for one."));
    }

    [Test]
    public void Product_ThrowsForAPerSecondOfNoKindWhereTheFormulaIsStatedForAnAngularVelocity()
    {
        var torque = new PhysicalQuantity(2, PhysicalQuantityType.Torque);
        var number = new PhysicalQuantity(1, PhysicalQuantityType.Dimensionless);
        var period = new PhysicalQuantity(0.02, PhysicalQuantityType.Time);

        var multiply = () => torque * (number / period);
        var reversed = () => (number / period) * torque;

        Assert.Multiple(() =>
        {
            Assert.That(multiply, Throws.TypeOf<InvalidOperationException>());
            Assert.That(reversed, Throws.TypeOf<InvalidOperationException>());
        });
    }

    [Test]
    public void Refusal_NamesTheOperandsAndTheOperationAsTheyWereWritten()
    {
        var number = new PhysicalQuantity(1, PhysicalQuantityType.Dimensionless);
        var perForcePerLength = number / new PhysicalQuantity(2, PhysicalQuantityType.ForcePerLength);
        var angle = new PhysicalQuantity(1, PhysicalQuantityType.Angle);

        var multiply = () => perForcePerLength * angle;
        var reversed = () => angle * perForcePerLength;

        Assert.Multiple(() =>
        {
            Assert.That(multiply, Throws.TypeOf<InvalidOperationException>().With.Message.StartsWith(
                "Cannot multiply ForcePerLength^-1 and Angle: no formula is stated for them, and Angle is a kind"));
            Assert.That(reversed, Throws.TypeOf<InvalidOperationException>().With.Message.StartsWith(
                "Cannot multiply Angle and ForcePerLength^-1: no formula is stated for them, and Angle is a kind"));
        });
    }

    [Test]
    public void ProductOfAFrequencyAndATime_IsANumber()
    {
        var frequency = new PhysicalQuantity(50, PhysicalQuantityType.Frequency);
        var time = new PhysicalQuantity(2, PhysicalQuantityType.Time);

        var cycles = frequency * time;

        Assert.That((cycles.Value, cycles.Type), Is.EqualTo((100.0, PhysicalQuantityType.Dimensionless)));
    }

    [Test]
    public void ProductWithAPower_IsNotHeldToAFormulaWithOtherUnits()
    {
        var squaredFrequency = new PhysicalQuantity(50, PhysicalQuantityType.Frequency, exponent: 2);
        var time = new PhysicalQuantity(2, PhysicalQuantityType.Time);

        var product = squaredFrequency * time;

        Assert.That((product.Value, product.Type, product.Exponent), Is.EqualTo((100.0, PhysicalQuantityType.Frequency, 1)));
    }

    [Test]
    public void QuotientWithTheUnitsOfTwoKindsAndNoFormula_IsLeftAsAPowerOfATime()
    {
        var pressure = new PhysicalQuantity(10, PhysicalQuantityType.Pressure);
        var dynamicViscosity = new PhysicalQuantity(5, PhysicalQuantityType.DynamicViscosity);

        var quotient = pressure / dynamicViscosity;

        Assert.That((quotient.Value, quotient.Type, quotient.Exponent), Is.EqualTo((2.0, PhysicalQuantityType.Time, -1)));
    }

    [TestCase(PhysicalQuantityType.AngularAcceleration, DimensionalOp.Divide, PhysicalQuantityType.Frequency, -1)]
    [TestCase(PhysicalQuantityType.AngularAcceleration, DimensionalOp.Divide, PhysicalQuantityType.AngularVelocity, -1)]
    [TestCase(PhysicalQuantityType.FrequencyDrift, DimensionalOp.Divide, PhysicalQuantityType.Frequency, -1)]
    [TestCase(PhysicalQuantityType.Frequency, DimensionalOp.Multiply, PhysicalQuantityType.AngularAcceleration, -3)]
    public void OperandsWhoseUnitsTwoKindsShare_DoNotNameAResultOfOtherUnits(
        PhysicalQuantityType left, DimensionalOp op, PhysicalQuantityType right, int expectedPower)
    {
        var first = new PhysicalQuantity(6, left);
        var second = new PhysicalQuantity(3, right);

        var result = op == DimensionalOp.Multiply ? first * second : first / second;

        Assert.That((result.Type, result.Exponent), Is.EqualTo((PhysicalQuantityType.Time, expectedPower)));
    }

    [Test]
    public void ProductWithTheUnitsOfTwoKindsAndNoFormula_ThrowsWhereNoPowerHasThoseUnits()
    {
        var work = new PhysicalQuantity(10, PhysicalQuantityType.Work);
        var time = new PhysicalQuantity(5, PhysicalQuantityType.Time);

        var multiply = () => work * time;

        Assert.That(multiply, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot multiply Work and Time: the result has the units of AngularMomentum and PhysicalAction, " +
            "which are different kinds of quantity, and no formula says which it is."));
    }

    [TestCase(PhysicalQuantityType.YoungModulus, PhysicalQuantityType.Ratio, PhysicalQuantityType.Stress)]
    [TestCase(PhysicalQuantityType.Force, PhysicalQuantityType.Length, PhysicalQuantityType.Work)]
    [TestCase(PhysicalQuantityType.Torque, PhysicalQuantityType.Angle, PhysicalQuantityType.Work)]
    [TestCase(PhysicalQuantityType.Length, PhysicalQuantityType.Angle, PhysicalQuantityType.Length)]
    [TestCase(PhysicalQuantityType.TorsionalStiffness, PhysicalQuantityType.Angle, PhysicalQuantityType.Torque)]
    [TestCase(PhysicalQuantityType.Luminance, PhysicalQuantityType.Area, PhysicalQuantityType.LuminousIntensity)]
    [TestCase(PhysicalQuantityType.LuminousIntensity, PhysicalQuantityType.SolidAngle, PhysicalQuantityType.LuminousFlux)]
    [TestCase(PhysicalQuantityType.Luminance, PhysicalQuantityType.SolidAngle, PhysicalQuantityType.Illuminance)]
    [TestCase(PhysicalQuantityType.AngularVelocity, PhysicalQuantityType.Time, PhysicalQuantityType.Angle)]
    [TestCase(PhysicalQuantityType.Charge, PhysicalQuantityType.Frequency, PhysicalQuantityType.Current)]
    [TestCase(PhysicalQuantityType.Volume, PhysicalQuantityType.Frequency, PhysicalQuantityType.VolumeFlowRate)]
    [TestCase(PhysicalQuantityType.PhysicalAction, PhysicalQuantityType.Frequency, PhysicalQuantityType.Energy)]
    public void Product_ResolvesThroughTheRulesOfTheTypedQuantities(PhysicalQuantityType left, PhysicalQuantityType right, PhysicalQuantityType expected)
    {
        var first = new PhysicalQuantity(4, left);
        var second = new PhysicalQuantity(2, right);

        var product = first * second;

        Assert.That(product.Type, Is.EqualTo(expected));
    }

    [TestCase(PhysicalQuantityType.Work, PhysicalQuantityType.Angle, PhysicalQuantityType.Torque)]
    [TestCase(PhysicalQuantityType.Torque, PhysicalQuantityType.Angle, PhysicalQuantityType.TorsionalStiffness)]
    [TestCase(PhysicalQuantityType.LuminousIntensity, PhysicalQuantityType.Area, PhysicalQuantityType.Luminance)]
    [TestCase(PhysicalQuantityType.LuminousFlux, PhysicalQuantityType.LuminousIntensity, PhysicalQuantityType.SolidAngle)]
    [TestCase(PhysicalQuantityType.Illuminance, PhysicalQuantityType.Luminance, PhysicalQuantityType.SolidAngle)]
    [TestCase(PhysicalQuantityType.Angle, PhysicalQuantityType.Time, PhysicalQuantityType.AngularVelocity)]
    [TestCase(PhysicalQuantityType.Length, PhysicalQuantityType.Length, PhysicalQuantityType.Ratio)]
    [TestCase(PhysicalQuantityType.Energy, PhysicalQuantityType.Frequency, PhysicalQuantityType.PhysicalAction)]
    [TestCase(PhysicalQuantityType.Frequency, PhysicalQuantityType.Time, PhysicalQuantityType.FrequencyDrift)]
    public void Quotient_ResolvesThroughTheRulesOfTheTypedQuantities(PhysicalQuantityType dividend, PhysicalQuantityType divisor, PhysicalQuantityType expected)
    {
        var first = new PhysicalQuantity(4, dividend);
        var second = new PhysicalQuantity(2, divisor);

        var quotient = first / second;

        Assert.That(quotient.Type, Is.EqualTo(expected));
    }

    [TestCase(-5.0)]
    [TestCase(5.0)]
    public void Abs_IsTheMagnitude(double volts)
    {
        var voltage = new PhysicalQuantity(volts, PhysicalQuantityType.Voltage);

        var magnitude = voltage.Abs();

        Assert.That(magnitude.Value, Is.EqualTo(5.0));
    }

    [Test]
    public void Abs_KeepsTheTypeAndTheExponent()
    {
        var power = new PhysicalQuantity(-5, PhysicalQuantityType.Power, exponent: 5);

        var magnitude = power.Abs();

        Assert.That((magnitude.Type, magnitude.Exponent), Is.EqualTo((PhysicalQuantityType.Power, 5)));
    }

    [TestCase(PhysicalQuantityType.Angle, 2, DimensionalOp.Divide, PhysicalQuantityType.AngularVelocity, 1)]
    [TestCase(PhysicalQuantityType.Angle, -1, DimensionalOp.Multiply, PhysicalQuantityType.AngularVelocity, -1)]
    [TestCase(PhysicalQuantityType.SolidAngle, 2, DimensionalOp.Multiply, PhysicalQuantityType.LuminousIntensity, 1)]
    public void StatedFormula_DoesNotTakeAPowerOfAnAngleForTheAngle(
        PhysicalQuantityType angle, int power, DimensionalOp op, PhysicalQuantityType right, int rightPower)
    {
        var first = new PhysicalQuantity(4, angle, power);
        var second = new PhysicalQuantity(2, right, rightPower);

        var resolve = () => op == DimensionalOp.Multiply ? first * second : first / second;

        Assert.That(resolve, Throws.TypeOf<InvalidOperationException>());
    }

    [TestCase(PhysicalQuantityType.Dimensionless, DimensionalOp.Multiply, 2)]
    [TestCase(PhysicalQuantityType.Dimensionless, DimensionalOp.Divide, -1)]
    [TestCase(PhysicalQuantityType.Ratio, DimensionalOp.Divide, -1)]
    public void PowerOfAnAngle_ScaledByANumberOrARatio_KeepsItsPower(PhysicalQuantityType scale, DimensionalOp op, int power)
    {
        var angle = new PhysicalQuantity(4, PhysicalQuantityType.Angle, power);
        var number = new PhysicalQuantity(2, scale);

        var scaled = op == DimensionalOp.Multiply ? angle * number : angle / number;

        Assert.That((scaled.Type, scaled.Exponent), Is.EqualTo((PhysicalQuantityType.Angle, power)));
    }

    [Test]
    public void Product_IsNamedTheSameInEitherOrderOfItsFactors()
    {
        var types = Enum.GetValues<PhysicalQuantityType>();
        var powers = new[] { -2, -1, 1, 2 };

        var named = (
            from left in types
            from right in types
            from leftPower in powers
            from rightPower in powers
            let inOneOrder = Named(left, leftPower, right, rightPower)
            let inTheOther = Named(right, rightPower, left, leftPower)
            where inOneOrder != inTheOther
            select $"{left}^{leftPower} * {right}^{rightPower} is {inOneOrder}, and in the other order {inTheOther}").ToArray();

        Assert.That(named, Is.Empty);
    }

    [Test]
    public void ProductOfOneOverAWavenumberAndOneOverAPeriod_IsTheVelocityThatAWavelengthOverAPeriodIs()
    {
        var perWavenumber = new PhysicalQuantity(2, PhysicalQuantityType.Wavenumber, exponent: -1);
        var perPeriod = new PhysicalQuantity(3, PhysicalQuantityType.Period, exponent: -1);

        var product = perWavenumber * perPeriod;
        var reversed = perPeriod * perWavenumber;

        Assert.Multiple(() =>
        {
            Assert.That((product.Value, product.Type, product.Exponent), Is.EqualTo((6.0, PhysicalQuantityType.Velocity, 1)));
            Assert.That((reversed.Value, reversed.Type, reversed.Exponent), Is.EqualTo((6.0, PhysicalQuantityType.Velocity, 1)));
        });
    }

    // One over a wavenumber is a wavelength, and a wavelength over a time that is not said to be a period is
    // refused: as a product with one over the time, as a quotient by it, and written as the wavelength itself.
    [Test]
    public void OneOverAWavenumber_IsTheWavelengthInAProductAndInAQuotient()
    {
        var perWavenumber = new PhysicalQuantity(2, PhysicalQuantityType.Wavenumber, exponent: -1);
        var wavelength = new PhysicalQuantity(2, PhysicalQuantityType.Wavelength);
        var time = new PhysicalQuantity(4, PhysicalQuantityType.Time);
        var perSecond = new PhysicalQuantity(0.25, PhysicalQuantityType.Time, exponent: -1);
        var period = new PhysicalQuantity(4, PhysicalQuantityType.Period);

        var overAPeriod = perWavenumber / period;

        Assert.Multiple(() =>
        {
            Assert.That((overAPeriod.Value, overAPeriod.Type, overAPeriod.Exponent), Is.EqualTo((0.5, PhysicalQuantityType.Velocity, 1)));
            Assert.That(() => wavelength / time, Throws.TypeOf<InvalidOperationException>());
            Assert.That(() => perWavenumber / time, Throws.TypeOf<InvalidOperationException>());
            Assert.That(() => perWavenumber * perSecond, Throws.TypeOf<InvalidOperationException>());
        });
    }

    // What the runtime layer names a product, or "refused".
    private static string Named(PhysicalQuantityType left, int leftPower, PhysicalQuantityType right, int rightPower)
    {
        try
        {
            return DimensionalAnalysisEngine.MultiplyQuantities(left, leftPower, right, rightPower).ToString();
        }
        catch (InvalidOperationException)
        {
            return "refused";
        }
    }

    [TestCase(PhysicalQuantityType.Current, PhysicalQuantityType.Charge)]
    [TestCase(PhysicalQuantityType.VolumeFlowRate, PhysicalQuantityType.Volume)]
    public void QuotientThatIsAFrequencyByOneFormulaAndAnAngularVelocityByAnother_IsRefusedWithBothNamed(
        PhysicalQuantityType dividend, PhysicalQuantityType divisor)
    {
        var first = new PhysicalQuantity(6, dividend);
        var second = new PhysicalQuantity(2, divisor);

        var divide = () => first / second;

        Assert.That(divide, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            $"Cannot divide {dividend} and {divisor}: one formula makes it AngularVelocity and another Frequency, " +
            "and the operands do not say which."));
    }

    [Test]
    public void QuotientOfARatioByACurvature_IsTheLengthThatANumberOverItIs()
    {
        var ratio = new PhysicalQuantity(1, PhysicalQuantityType.Ratio);
        var curvature = new PhysicalQuantity(2, PhysicalQuantityType.Curvature);

        var radius = ratio / curvature;

        Assert.That((radius.Value, radius.Type, radius.Exponent), Is.EqualTo((0.5, PhysicalQuantityType.Length, 1)));
    }

    [TestCase(PhysicalQuantityType.Length, 2, DimensionalOp.Multiply)]
    [TestCase(PhysicalQuantityType.Frequency, -1, DimensionalOp.Divide)]
    public void PowerScaledByARatio_StaysWhatItWas(PhysicalQuantityType type, int power, DimensionalOp op)
    {
        var quantity = new PhysicalQuantity(6, type, power);
        var ratio = new PhysicalQuantity(3, PhysicalQuantityType.Ratio);

        var scaled = op == DimensionalOp.Multiply ? quantity * ratio : quantity / ratio;

        Assert.That((scaled.Type, scaled.Exponent), Is.EqualTo((type, power)));
    }
}
