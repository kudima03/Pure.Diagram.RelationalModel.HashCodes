using System.Collections;
using Pure.Diagram.RelationalModel.Abstractions;
using Pure.HashCodes;
using Pure.HashCodes.Abstractions;
using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.String;

namespace Pure.Diagram.RelationalModel.HashCodes;

public sealed record DiagramSeriesRelationalModelHash : IDeterminedHash
{
    private static readonly byte[] TypePrefix =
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

    private readonly IDeterminedHash _idHash;

    private readonly IDeterminedHash _diagramIdHash;

    private readonly IDeterminedHash _labelHash;

    private readonly IDeterminedHash _sourceHash;

    private readonly IDeterminedHash _colorHash;

    public DiagramSeriesRelationalModelHash(IDiagramSeriesRelationalModel model)
        : this(model.Id, model.DiagramId, model.Label, model.Source, model.Color) { }

    public DiagramSeriesRelationalModelHash(
        IGuid id,
        IGuid diagramId,
        IString label,
        IString source,
        IString color
    )
        : this(new DeterminedHash(id), diagramId, label, source, color) { }

    public DiagramSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid diagramId,
        IString label,
        IString source,
        IString color
    )
        : this(idHash, new DeterminedHash(diagramId), label, source, color) { }

    public DiagramSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash diagramIdHash,
        IString label,
        IString source,
        IString color
    )
        : this(new DeterminedHash(id), diagramIdHash, label, source, color) { }

    public DiagramSeriesRelationalModelHash(
        IGuid id,
        IGuid diagramId,
        IDeterminedHash labelHash,
        IString source,
        IString color
    )
        : this(new DeterminedHash(id), diagramId, labelHash, source, color) { }

    public DiagramSeriesRelationalModelHash(
        IGuid id,
        IGuid diagramId,
        IString label,
        IDeterminedHash sourceHash,
        IString color
    )
        : this(new DeterminedHash(id), diagramId, label, sourceHash, color) { }

    public DiagramSeriesRelationalModelHash(
        IGuid id,
        IGuid diagramId,
        IString label,
        IString source,
        IDeterminedHash colorHash
    )
        : this(new DeterminedHash(id), diagramId, label, source, colorHash) { }

    public DiagramSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash diagramIdHash,
        IString label,
        IString source,
        IString color
    )
        : this(idHash, diagramIdHash, new DeterminedHash(label), source, color) { }

    public DiagramSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid diagramId,
        IDeterminedHash labelHash,
        IString source,
        IString color
    )
        : this(idHash, new DeterminedHash(diagramId), labelHash, source, color) { }

    public DiagramSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash diagramIdHash,
        IDeterminedHash labelHash,
        IString source,
        IString color
    )
        : this(new DeterminedHash(id), diagramIdHash, labelHash, source, color) { }

    public DiagramSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid diagramId,
        IString label,
        IDeterminedHash sourceHash,
        IString color
    )
        : this(idHash, new DeterminedHash(diagramId), label, sourceHash, color) { }

    public DiagramSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash diagramIdHash,
        IString label,
        IDeterminedHash sourceHash,
        IString color
    )
        : this(new DeterminedHash(id), diagramIdHash, label, sourceHash, color) { }

    public DiagramSeriesRelationalModelHash(
        IGuid id,
        IGuid diagramId,
        IDeterminedHash labelHash,
        IDeterminedHash sourceHash,
        IString color
    )
        : this(new DeterminedHash(id), diagramId, labelHash, sourceHash, color) { }

    public DiagramSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid diagramId,
        IString label,
        IString source,
        IDeterminedHash colorHash
    )
        : this(idHash, new DeterminedHash(diagramId), label, source, colorHash) { }

    public DiagramSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash diagramIdHash,
        IString label,
        IString source,
        IDeterminedHash colorHash
    )
        : this(new DeterminedHash(id), diagramIdHash, label, source, colorHash) { }

    public DiagramSeriesRelationalModelHash(
        IGuid id,
        IGuid diagramId,
        IDeterminedHash labelHash,
        IString source,
        IDeterminedHash colorHash
    )
        : this(new DeterminedHash(id), diagramId, labelHash, source, colorHash) { }

    public DiagramSeriesRelationalModelHash(
        IGuid id,
        IGuid diagramId,
        IString label,
        IDeterminedHash sourceHash,
        IDeterminedHash colorHash
    )
        : this(new DeterminedHash(id), diagramId, label, sourceHash, colorHash) { }

    public DiagramSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash diagramIdHash,
        IDeterminedHash labelHash,
        IString source,
        IString color
    )
        : this(idHash, diagramIdHash, labelHash, new DeterminedHash(source), color) { }

    public DiagramSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash diagramIdHash,
        IString label,
        IDeterminedHash sourceHash,
        IString color
    )
        : this(idHash, diagramIdHash, new DeterminedHash(label), sourceHash, color) { }

    public DiagramSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid diagramId,
        IDeterminedHash labelHash,
        IDeterminedHash sourceHash,
        IString color
    )
        : this(idHash, new DeterminedHash(diagramId), labelHash, sourceHash, color) { }

    public DiagramSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash diagramIdHash,
        IDeterminedHash labelHash,
        IDeterminedHash sourceHash,
        IString color
    )
        : this(new DeterminedHash(id), diagramIdHash, labelHash, sourceHash, color) { }

    public DiagramSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash diagramIdHash,
        IString label,
        IString source,
        IDeterminedHash colorHash
    )
        : this(idHash, diagramIdHash, new DeterminedHash(label), source, colorHash) { }

    public DiagramSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid diagramId,
        IDeterminedHash labelHash,
        IString source,
        IDeterminedHash colorHash
    )
        : this(idHash, new DeterminedHash(diagramId), labelHash, source, colorHash) { }

    public DiagramSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash diagramIdHash,
        IDeterminedHash labelHash,
        IString source,
        IDeterminedHash colorHash
    )
        : this(new DeterminedHash(id), diagramIdHash, labelHash, source, colorHash) { }

    public DiagramSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid diagramId,
        IString label,
        IDeterminedHash sourceHash,
        IDeterminedHash colorHash
    )
        : this(idHash, new DeterminedHash(diagramId), label, sourceHash, colorHash) { }

    public DiagramSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash diagramIdHash,
        IString label,
        IDeterminedHash sourceHash,
        IDeterminedHash colorHash
    )
        : this(new DeterminedHash(id), diagramIdHash, label, sourceHash, colorHash) { }

    public DiagramSeriesRelationalModelHash(
        IGuid id,
        IGuid diagramId,
        IDeterminedHash labelHash,
        IDeterminedHash sourceHash,
        IDeterminedHash colorHash
    )
        : this(new DeterminedHash(id), diagramId, labelHash, sourceHash, colorHash) { }

    public DiagramSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash diagramIdHash,
        IDeterminedHash labelHash,
        IDeterminedHash sourceHash,
        IString color
    )
        : this(idHash, diagramIdHash, labelHash, sourceHash, new DeterminedHash(color))
    { }

    public DiagramSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash diagramIdHash,
        IDeterminedHash labelHash,
        IString source,
        IDeterminedHash colorHash
    )
        : this(idHash, diagramIdHash, labelHash, new DeterminedHash(source), colorHash)
    { }

    public DiagramSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash diagramIdHash,
        IString label,
        IDeterminedHash sourceHash,
        IDeterminedHash colorHash
    )
        : this(idHash, diagramIdHash, new DeterminedHash(label), sourceHash, colorHash)
    { }

    public DiagramSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid diagramId,
        IDeterminedHash labelHash,
        IDeterminedHash sourceHash,
        IDeterminedHash colorHash
    )
        : this(idHash, new DeterminedHash(diagramId), labelHash, sourceHash, colorHash)
    { }

    public DiagramSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash diagramIdHash,
        IDeterminedHash labelHash,
        IDeterminedHash sourceHash,
        IDeterminedHash colorHash
    )
        : this(new DeterminedHash(id), diagramIdHash, labelHash, sourceHash, colorHash)
    { }

    public DiagramSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash diagramIdHash,
        IDeterminedHash labelHash,
        IDeterminedHash sourceHash,
        IDeterminedHash colorHash
    )
    {
        _idHash = idHash;
        _diagramIdHash = diagramIdHash;
        _labelHash = labelHash;
        _sourceHash = sourceHash;
        _colorHash = colorHash;
    }

    public IEnumerator<byte> GetEnumerator()
    {
        return new DeterminedHash(
            TypePrefix
                .Concat(_idHash)
                .Concat(_diagramIdHash)
                .Concat(_labelHash)
                .Concat(_sourceHash)
                .Concat(_colorHash)
        ).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public bool Equals(DiagramSeriesRelationalModelHash? other)
    {
        throw new NotSupportedException();
    }

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }
}
