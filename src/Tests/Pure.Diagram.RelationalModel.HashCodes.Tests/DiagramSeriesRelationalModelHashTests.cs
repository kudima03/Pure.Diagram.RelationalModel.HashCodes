using System.Collections;
using Pure.Diagram.RelationalModel.Abstractions;
using Pure.HashCodes;
using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Random.String;
using Guid = Pure.Primitives.Guid.Guid;
using String = Pure.Primitives.String.String;

namespace Pure.Diagram.RelationalModel.HashCodes.Tests;

public sealed record DiagramSeriesRelationalModelHashTests
{
    private readonly byte[] _typePrefix =
    [
        201,
        25,
        157,
        1,
        204,
        13,
        106,
        123,
        136,
        91,
        21,
        239,
        183,
        107,
        218,
        55,
    ];

    [Fact]
    public void ProduceCorrectHashFromModel()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        IEnumerable<byte> expected = new DeterminedHash(
            _typePrefix
                .Concat(new DeterminedHash(id))
                .Concat(new DeterminedHash(diagramId))
                .Concat(new DeterminedHash(label))
                .Concat(new DeterminedHash(source))
                .Concat(new DeterminedHash(color))
        );

        Assert.Equal(expected, new DiagramSeriesRelationalModelHash(model));
    }

    [Fact]
    public void ProduceCorrectHashFromValues()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            id,
            diagramId,
            label,
            source,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            new DeterminedHash(id),
            diagramId,
            label,
            source,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromDiagramIdHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            id,
            new DeterminedHash(diagramId),
            label,
            source,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashDiagramIdHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(diagramId),
            label,
            source,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLabelHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            id,
            diagramId,
            new DeterminedHash(label),
            source,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLabelHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            new DeterminedHash(id),
            diagramId,
            new DeterminedHash(label),
            source,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromDiagramIdHashLabelHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            id,
            new DeterminedHash(diagramId),
            new DeterminedHash(label),
            source,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashDiagramIdHashLabelHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(diagramId),
            new DeterminedHash(label),
            source,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromSourceHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            id,
            diagramId,
            label,
            new DeterminedHash(source),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashSourceHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            new DeterminedHash(id),
            diagramId,
            label,
            new DeterminedHash(source),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromDiagramIdHashSourceHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            id,
            new DeterminedHash(diagramId),
            label,
            new DeterminedHash(source),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashDiagramIdHashSourceHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(diagramId),
            label,
            new DeterminedHash(source),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLabelHashSourceHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            id,
            diagramId,
            new DeterminedHash(label),
            new DeterminedHash(source),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLabelHashSourceHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            new DeterminedHash(id),
            diagramId,
            new DeterminedHash(label),
            new DeterminedHash(source),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromDiagramIdHashLabelHashSourceHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            id,
            new DeterminedHash(diagramId),
            new DeterminedHash(label),
            new DeterminedHash(source),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashDiagramIdHashLabelHashSourceHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(diagramId),
            new DeterminedHash(label),
            new DeterminedHash(source),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromColorHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            id,
            diagramId,
            label,
            source,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashColorHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            new DeterminedHash(id),
            diagramId,
            label,
            source,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromDiagramIdHashColorHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            id,
            new DeterminedHash(diagramId),
            label,
            source,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashDiagramIdHashColorHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(diagramId),
            label,
            source,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLabelHashColorHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            id,
            diagramId,
            new DeterminedHash(label),
            source,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLabelHashColorHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            new DeterminedHash(id),
            diagramId,
            new DeterminedHash(label),
            source,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromDiagramIdHashLabelHashColorHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            id,
            new DeterminedHash(diagramId),
            new DeterminedHash(label),
            source,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashDiagramIdHashLabelHashColorHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(diagramId),
            new DeterminedHash(label),
            source,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            id,
            diagramId,
            label,
            new DeterminedHash(source),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            new DeterminedHash(id),
            diagramId,
            label,
            new DeterminedHash(source),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromDiagramIdHashSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            id,
            new DeterminedHash(diagramId),
            label,
            new DeterminedHash(source),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashDiagramIdHashSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(diagramId),
            label,
            new DeterminedHash(source),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLabelHashSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            id,
            diagramId,
            new DeterminedHash(label),
            new DeterminedHash(source),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLabelHashSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            new DeterminedHash(id),
            diagramId,
            new DeterminedHash(label),
            new DeterminedHash(source),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromDiagramIdHashLabelHashSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            id,
            new DeterminedHash(diagramId),
            new DeterminedHash(label),
            new DeterminedHash(source),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromHashes()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        DiagramSeriesRelationalModelHash expected = new DiagramSeriesRelationalModelHash(
            model
        );
        DiagramSeriesRelationalModelHash actual = new DiagramSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(diagramId),
            new DeterminedHash(label),
            new DeterminedHash(source),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceDifferentHashForDifferentColor()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();

        DiagramSeriesRelationalModelHash first = new DiagramSeriesRelationalModelHash(
            id,
            diagramId,
            label,
            source,
            new String("#1F77B4")
        );
        DiagramSeriesRelationalModelHash second = new DiagramSeriesRelationalModelHash(
            id,
            diagramId,
            label,
            source,
            new String("#FF7F0E")
        );

        Assert.False(first.SequenceEqual(second));
    }

    [Fact]
    public void ProduceSameHashForSameColor()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();

        DiagramSeriesRelationalModelHash first = new DiagramSeriesRelationalModelHash(
            id,
            diagramId,
            label,
            source,
            new String("#1F77B4")
        );
        DiagramSeriesRelationalModelHash second = new DiagramSeriesRelationalModelHash(
            id,
            diagramId,
            label,
            source,
            new String("#1F77B4")
        );

        Assert.True(first.SequenceEqual(second));
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        IEnumerable hashEnumerable = new DiagramSeriesRelationalModelHash(model);
        IEnumerator<byte> expectedHash = new DeterminedHash(
            _typePrefix
                .Concat(new DeterminedHash(model.Id))
                .Concat(new DeterminedHash(model.DiagramId))
                .Concat(new DeterminedHash(model.Label))
                .Concat(new DeterminedHash(model.Source))
                .Concat(new DeterminedHash(model.Color))
        ).GetEnumerator();

        bool equal = true;

        foreach (object item in hashEnumerable)
        {
            _ = expectedHash.MoveNext();
            if ((byte)item != expectedHash.Current)
            {
                equal = false;
                break;
            }
        }

        Assert.True(equal);
    }

    [Fact]
    public void ProducesCorrectHash()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRelationalModel model = new DiagramSeriesRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        IEnumerable<byte> expectedHash = new DeterminedHash(
            _typePrefix
                .Concat(new DeterminedHash(model.Id))
                .Concat(new DeterminedHash(model.DiagramId))
                .Concat(new DeterminedHash(model.Label))
                .Concat(new DeterminedHash(model.Source))
                .Concat(new DeterminedHash(model.Color))
        );

        Assert.Equal(expectedHash, new DiagramSeriesRelationalModelHash(model));
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DiagramSeriesRelationalModelHash(
                new Guid(),
                new Guid(),
                new RandomString(),
                new RandomString(),
                new RandomString()
            ).Equals(
                new DiagramSeriesRelationalModelHash(
                    new Guid(),
                    new Guid(),
                    new RandomString(),
                    new RandomString(),
                    new RandomString()
                )
            )
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DiagramSeriesRelationalModelHash(
                new Guid(),
                new Guid(),
                new RandomString(),
                new RandomString(),
                new RandomString()
            ).Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DiagramSeriesRelationalModelHash(
                new Guid(),
                new Guid(),
                new RandomString(),
                new RandomString(),
                new RandomString()
            ).GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DiagramSeriesRelationalModelHash(
                new Guid(),
                new Guid(),
                new RandomString(),
                new RandomString(),
                new RandomString()
            ).ToString()
        );
    }
}
