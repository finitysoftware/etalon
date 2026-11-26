using Etalon.Generator.SourceGenerator;

namespace Etalon.Generator.Tests.Rules;

[TestFixture]
public class RuleBuilderTests
{
    private static readonly Dictionary<(QType, Op, QType), QType> NothingDecided = new();

    [Test]
    public void Build_GivesTheProductInBothOrdersAndBothQuotients()
    {
        var relations = new[] { new Relation(QType.Force, QType.Mass, QType.Acceleration) };

        var rules = RuleBuilder.Build(relations, NothingDecided);

        Assert.Multiple(() =>
        {
            Assert.That(rules[(QType.Mass, Op.Multiply, QType.Acceleration)], Is.EqualTo(QType.Force));
            Assert.That(rules[(QType.Acceleration, Op.Multiply, QType.Mass)], Is.EqualTo(QType.Force));
            Assert.That(rules[(QType.Force, Op.Divide, QType.Mass)], Is.EqualTo(QType.Acceleration));
            Assert.That(rules[(QType.Force, Op.Divide, QType.Acceleration)], Is.EqualTo(QType.Mass));
        });
    }

    [Test]
    public void Build_ThrowsForARelationWhoseUnitsDoNotMatch()
    {
        var relations = new[] { new Relation(QType.Force, QType.Mass, QType.Velocity) };

        Assert.That(
            () => RuleBuilder.Build(relations, NothingDecided),
            Throws.InvalidOperationException.With.Message.Contains("Force = Mass × Velocity"));
    }

    [Test]
    public void Build_ThrowsForAnExpressionTwoRelationsGiveDifferently()
    {
        var relations = new[]
        {
            new Relation(QType.Work, QType.Force, QType.Length),
            new Relation(QType.Torque, QType.Force, QType.Length),
        };

        Assert.That(
            () => RuleBuilder.Build(relations, NothingDecided),
            Throws.InvalidOperationException.With.Message.Contains("Force Multiply Length gives both Work and Torque"));
    }

    [Test]
    public void Build_TakesTheDecisionForAnExpressionTwoRelationsGiveDifferently()
    {
        var relations = new[]
        {
            new Relation(QType.Work, QType.Force, QType.Length),
            new Relation(QType.Torque, QType.Force, QType.Length),
        };
        var decided = new Dictionary<(QType, Op, QType), QType>
        {
            { (QType.Force, Op.Multiply, QType.Length), QType.Work },
            { (QType.Length, Op.Multiply, QType.Force), QType.Work },
        };

        var rules = RuleBuilder.Build(relations, decided);

        Assert.Multiple(() =>
        {
            Assert.That(rules[(QType.Force, Op.Multiply, QType.Length)], Is.EqualTo(QType.Work));
            Assert.That(rules[(QType.Length, Op.Multiply, QType.Force)], Is.EqualTo(QType.Work));
            Assert.That(rules[(QType.Torque, Op.Divide, QType.Force)], Is.EqualTo(QType.Length));
        });
    }

    [Test]
    public void Build_GivesNoRuleForAnExpressionTwoRelationsGiveAsTheTwoSidesOfAConversion()
    {
        var relations = new[]
        {
            new Relation(QType.Velocity, QType.Length, QType.Frequency),
            new Relation(QType.Velocity, QType.Length, QType.AngularVelocity),
        };

        var rules = RuleBuilder.Build(relations, NothingDecided);

        Assert.Multiple(() =>
        {
            Assert.That(rules.ContainsKey((QType.Velocity, Op.Divide, QType.Length)), Is.False);
            Assert.That(rules[(QType.Length, Op.Multiply, QType.Frequency)], Is.EqualTo(QType.Velocity));
            Assert.That(rules[(QType.Length, Op.Multiply, QType.AngularVelocity)], Is.EqualTo(QType.Velocity));
            Assert.That(rules[(QType.Velocity, Op.Divide, QType.Frequency)], Is.EqualTo(QType.Length));
            Assert.That(rules[(QType.Velocity, Op.Divide, QType.AngularVelocity)], Is.EqualTo(QType.Length));
        });
    }

    [Test]
    public void Build_GivesNoRuleWhereARelationGivesSuchAnExpressionOnceMore()
    {
        var relations = new[]
        {
            new Relation(QType.Velocity, QType.Length, QType.Frequency),
            new Relation(QType.Velocity, QType.Length, QType.AngularVelocity),
            new Relation(QType.Velocity, QType.Length, QType.Frequency),
        };

        var rules = RuleBuilder.Build(relations, NothingDecided);

        Assert.That(rules.ContainsKey((QType.Velocity, Op.Divide, QType.Length)), Is.False);
    }

    [Test]
    public void Build_ThrowsForADecisionBetweenTheTwoSidesOfAConversion()
    {
        var relations = new[]
        {
            new Relation(QType.Velocity, QType.Length, QType.Frequency),
            new Relation(QType.Velocity, QType.Length, QType.AngularVelocity),
        };
        var decided = new Dictionary<(QType, Op, QType), QType>
        {
            { (QType.Velocity, Op.Divide, QType.Length), QType.AngularVelocity },
        };

        Assert.That(
            () => RuleBuilder.Build(relations, decided),
            Throws.InvalidOperationException.With.Message.Contains(
                "Velocity Divide Length is decided as AngularVelocity, and a relation gives Frequency"));
    }

    [Test]
    public void Build_GivesNoRuleForAnExpressionTwoRelationsGiveAsTwoKindsOfTheirOwn()
    {
        var relations = new[]
        {
            new Relation(QType.Angle, QType.AngularWavenumber, QType.Length),
            new Relation(QType.Angle, QType.Curvature, QType.Length),
        };

        var rules = RuleBuilder.Build(relations, NothingDecided);

        Assert.Multiple(() =>
        {
            Assert.That(rules.ContainsKey((QType.Angle, Op.Divide, QType.Length)), Is.False);
            Assert.That(rules[(QType.AngularWavenumber, Op.Multiply, QType.Length)], Is.EqualTo(QType.Angle));
            Assert.That(rules[(QType.Curvature, Op.Multiply, QType.Length)], Is.EqualTo(QType.Angle));
        });
    }

    [Test]
    public void Build_ThrowsForADecisionBetweenTwoKindsOfTheirOwn()
    {
        var relations = new[]
        {
            new Relation(QType.Angle, QType.AngularWavenumber, QType.Length),
            new Relation(QType.Angle, QType.Curvature, QType.Length),
        };
        var decided = new Dictionary<(QType, Op, QType), QType>
        {
            { (QType.Angle, Op.Divide, QType.Length), QType.AngularWavenumber },
        };

        Assert.That(
            () => RuleBuilder.Build(relations, decided),
            Throws.InvalidOperationException.With.Message.Contains(
                "Angle Divide Length is decided as AngularWavenumber, and a relation gives Curvature"));
    }

    [Test]
    public void Build_GivesNoRuleWhereOneRelationGivesASideOfAConversionAndAnotherANameOfTheOtherSide()
    {
        var relations = new[]
        {
            new Relation(QType.Resistance, QType.Inductance, QType.AngularVelocity),
            new Relation(QType.Resistance, QType.Inductance, QType.DecayConstant),
        };

        var rules = RuleBuilder.Build(relations, NothingDecided);

        Assert.That(rules.ContainsKey((QType.Resistance, Op.Divide, QType.Inductance)), Is.False);
    }

    [Test]
    public void Build_ThrowsForADecisionBetweenASideOfAConversionAndANameOfTheOtherSide()
    {
        var relations = new[]
        {
            new Relation(QType.Resistance, QType.Inductance, QType.AngularVelocity),
            new Relation(QType.Resistance, QType.Inductance, QType.DecayConstant),
        };
        var decided = new Dictionary<(QType, Op, QType), QType>
        {
            { (QType.Resistance, Op.Divide, QType.Inductance), QType.DecayConstant },
        };

        Assert.That(
            () => RuleBuilder.Build(relations, decided),
            Throws.InvalidOperationException.With.Message.Contains(
                "Resistance Divide Inductance is decided as DecayConstant, and a relation gives AngularVelocity"));
    }

    [Test]
    public void Build_GivesNoRuleForSuchAnExpressionInWhateverOrderItsRelationsAreStated()
    {
        var relations = new[]
        {
            new Relation(QType.Resistance, QType.Inductance, QType.DecayConstant),
            new Relation(QType.Resistance, QType.Inductance, QType.Frequency),
            new Relation(QType.Resistance, QType.Inductance, QType.AngularVelocity),
        };

        var rules = RuleBuilder.Build(relations, NothingDecided);

        Assert.That(rules.ContainsKey((QType.Resistance, Op.Divide, QType.Inductance)), Is.False);
    }

    [Test]
    public void Build_ThrowsForADecisionNoRelationGives()
    {
        var relations = new[] { new Relation(QType.Energy, QType.Power, QType.Time) };
        var decided = new Dictionary<(QType, Op, QType), QType>
        {
            { (QType.Force, Op.Multiply, QType.Length), QType.Work },
        };

        Assert.That(
            () => RuleBuilder.Build(relations, decided),
            Throws.InvalidOperationException.With.Message.Contains("Force Multiply Length is decided as Work, which no relation gives"));
    }
}
