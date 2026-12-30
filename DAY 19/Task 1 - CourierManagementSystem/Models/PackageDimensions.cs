using CourierManagement.Interfaces;

namespace CourierManagement.Models;

public struct PackageDimensions : IMeasurable
{
    public double Length { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }

    public PackageDimensions(double length, double width, double height)
    {
        if (!double.IsFinite(length) || !double.IsFinite(width) || !double.IsFinite(height)
            || length <= 0 || width <= 0 || height <= 0)
            throw new ArgumentException("Dimensions must be positive finite numbers.");

        Length = length;
        Width = width;
        Height = height;
    }

    public double CalculateVolume() => Length * Width * Height;

    public double CalculateVolumetricWeight() => CalculateVolume() / 5000;

    public void DisplayDimensions()
    {
        Console.WriteLine($"Length: {Length:0.##} cm");
        Console.WriteLine($"Width: {Width:0.##} cm");
        Console.WriteLine($"Height: {Height:0.##} cm");
        Console.WriteLine($"Volume: {CalculateVolume():0.##} cm³");
        Console.WriteLine($"Volumetric Weight: {CalculateVolumetricWeight():0.##} kg");
    }
}
