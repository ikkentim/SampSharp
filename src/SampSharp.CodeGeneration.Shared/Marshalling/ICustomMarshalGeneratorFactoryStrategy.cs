namespace SampSharp.CodeGeneration.Shared.Marshalling;

public interface ICustomMarshalGeneratorFactoryStrategy
{
    IMarshalShapeGenerator Create(MarshallerShape shape);
}