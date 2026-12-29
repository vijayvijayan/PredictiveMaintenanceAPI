
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using PredictiveMaintenanceAPI.Models;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PredictiveMaintenanceAPI.Services
{
    public class PackageInspectionService : IDisposable
    {
        // Stores the preprocessed image and resizing information
        private class PreprocessedImage
        {
            public DenseTensor<float> Tensor { get; set; } = null!;
            public float Scale { get; set; }
            public int PadLeft { get; set; }
            public int PadTop { get; set; }
            public int OriginalWidth { get; set; }
            public int OriginalHeight { get; set; }
        }

        private readonly InferenceSession _session;

        // Constructor
        public PackageInspectionService()
        {
            string modelPath = Path.Combine(
                AppContext.BaseDirectory,
                "MLData",
                "best.onnx"
            );

            _session = new InferenceSession(modelPath);
        }

        // Release ONNX resources
        public void Dispose()
        {
            _session.Dispose();
        }

        // Preprocess uploaded image using SkiaSharp
        private PreprocessedImage PreprocessImage(Stream imageStream)
        {
            using var image = SKBitmap.Decode(imageStream);

            if (image == null)
            {
                throw new InvalidOperationException(
                    "Unable to decode uploaded image."
                );
            }

            int originalWidth = image.Width;
            int originalHeight = image.Height;

            float scale = Math.Min(
                640f / originalWidth,
                640f / originalHeight
            );

            int resizedWidth = (int)Math.Round(originalWidth * scale);
            int resizedHeight = (int)Math.Round(originalHeight * scale);

            int padLeft = (640 - resizedWidth) / 2;
            int padTop = (640 - resizedHeight) / 2;

            using var canvasBitmap = new SKBitmap(
                640,
                640,
                SKColorType.Rgba8888,
                SKAlphaType.Opaque
            );

            using (var canvas = new SKCanvas(canvasBitmap))
            {
                canvas.Clear(new SKColor(114, 114, 114));

                var sourceRect = new SKRect(
                    0,
                    0,
                    originalWidth,
                    originalHeight
                );

                var destinationRect = new SKRect(
                    padLeft,
                    padTop,
                    padLeft + resizedWidth,
                    padTop + resizedHeight
                );

                canvas.DrawBitmap(
                    image,
                    sourceRect,
                    destinationRect,
                    new SKSamplingOptions(
                        SKFilterMode.Linear,
                        SKMipmapMode.None
                    )
                );
            }

            var tensor = new DenseTensor<float>(
                new[] { 1, 3, 640, 640 }
            );

            for (int y = 0; y < 640; y++)
            {
                for (int x = 0; x < 640; x++)
                {
                    SKColor pixel = canvasBitmap.GetPixel(x, y);

                    tensor[0, 0, y, x] = pixel.Red / 255f;
                    tensor[0, 1, y, x] = pixel.Green / 255f;
                    tensor[0, 2, y, x] = pixel.Blue / 255f;
                }
            }

            return new PreprocessedImage
            {
                Tensor = tensor,
                Scale = scale,
                PadLeft = padLeft,
                PadTop = padTop,
                OriginalWidth = originalWidth,
                OriginalHeight = originalHeight
            };
        }

        // Execute ONNX model
        private float[] RunInference(DenseTensor<float> imageTensor)
        {
            var inputs = new List<NamedOnnxValue>
            {
                NamedOnnxValue.CreateFromTensor("images", imageTensor)
            };

            using IDisposableReadOnlyCollection<DisposableNamedOnnxValue> results =
                _session.Run(inputs);

            var output = results.First().AsTensor<float>();

            return output.ToArray();
        }

        // Decode YOLO detection candidates
        private List<PackageDetection> DecodePredictions(
            float[] output,
            PreprocessedImage image,
            float confidenceThreshold = 0.25f)
        {
            const int numberOfCandidates = 8400;

            if (output.Length != 6 * numberOfCandidates)
            {
                throw new InvalidOperationException(
                    $"Unexpected YOLO output size: {output.Length}"
                );
            }

            var detections = new List<PackageDetection>();

            for (int i = 0; i < numberOfCandidates; i++)
            {
                float xCenter = output[i];
                float yCenter = output[8400 + i];
                float width = output[16800 + i];
                float height = output[25200 + i];

                float damagedConfidence = output[33600 + i];
                float normalConfidence = output[42000 + i];

                bool isDamaged = damagedConfidence > normalConfidence;

                float confidence = Math.Max(
                    damagedConfidence,
                    normalConfidence
                );

                if (confidence < confidenceThreshold)
                    continue;

                // Convert coordinates back to original image
                float x1 = (xCenter - width / 2 - image.PadLeft) / image.Scale;
                float y1 = (yCenter - height / 2 - image.PadTop) / image.Scale;

                float x2 = (xCenter + width / 2 - image.PadLeft) / image.Scale;
                float y2 = (yCenter + height / 2 - image.PadTop) / image.Scale;

                // Keep coordinates within image boundaries
                x1 = Math.Clamp(x1, 0, image.OriginalWidth);
                y1 = Math.Clamp(y1, 0, image.OriginalHeight);

                x2 = Math.Clamp(x2, 0, image.OriginalWidth);
                y2 = Math.Clamp(y2, 0, image.OriginalHeight);

                if (x2 <= x1 || y2 <= y1)
                    continue;

                detections.Add(new PackageDetection
                {
                    ClassName = isDamaged ? "Damaged" : "Normal",
                    Confidence = confidence,
                    X = x1,
                    Y = y1,
                    Width = x2 - x1,
                    Height = y2 - y1
                });
            }

            return detections;
        }

        // Calculate Intersection over Union
        private float CalculateIoU(
            PackageDetection a,
            PackageDetection b)
        {
            float x1 = Math.Max(a.X, b.X);
            float y1 = Math.Max(a.Y, b.Y);

            float x2 = Math.Min(a.X + a.Width, b.X + b.Width);
            float y2 = Math.Min(a.Y + a.Height, b.Y + b.Height);

            float intersectionWidth = Math.Max(0, x2 - x1);
            float intersectionHeight = Math.Max(0, y2 - y1);

            float intersectionArea =
                intersectionWidth * intersectionHeight;

            float areaA = a.Width * a.Height;
            float areaB = b.Width * b.Height;

            float unionArea = areaA + areaB - intersectionArea;

            return unionArea <= 0
                ? 0
                : intersectionArea / unionArea;
        }

        // Remove overlapping duplicate detections
        private List<PackageDetection> ApplyNms(
            List<PackageDetection> detections,
            float iouThreshold = 0.45f)
        {
            var selected = new List<PackageDetection>();

            var sorted = detections
                .OrderByDescending(x => x.Confidence)
                .ToList();

            while (sorted.Count > 0)
            {
                var best = sorted[0];

                selected.Add(best);
                sorted.RemoveAt(0);

                sorted = sorted
                    .Where(x =>
                        x.ClassName != best.ClassName ||
                        CalculateIoU(best, x) < iouThreshold)
                    .ToList();
            }

            return selected;
        }

        // Main prediction method
        public PackageDamagePrediction Predict(Stream imageStream)
        {
            if (imageStream == null || !imageStream.CanRead)
            {
                throw new ArgumentException("Invalid image stream.");
            }

            if (imageStream.CanSeek && imageStream.Length == 0)
            {
                throw new ArgumentException("Uploaded image is empty.");
            }

            // 1. Preprocess image
            var preprocessedImage = PreprocessImage(imageStream);

            // 2. Run ONNX inference
            var rawOutput = RunInference(preprocessedImage.Tensor);

            // 3. Decode predictions
            var detections = DecodePredictions(
                rawOutput,
                preprocessedImage
            );

            // 4. Apply NMS
            var finalDetections = ApplyNms(detections);

            // 5. Identify damaged packages
            var damagedDetections = finalDetections
                .Where(x => x.ClassName == "Damaged")
                .ToList();

            bool isDamaged = damagedDetections.Any();

            float confidence = detections.Any()
                ? detections.Max(d => d.Confidence)
                : 0;

            return new PackageDamagePrediction
            {
                IsDamaged = isDamaged,
                Confidence = confidence,
                Detections = finalDetections
            };
        }

        // Inspect ONNX input and output metadata
        public void InspectModel()
        {
            Console.WriteLine("===== MODEL INPUTS =====");

            foreach (var input in _session.InputMetadata)
            {
                Console.WriteLine($"Name: {input.Key}");
                Console.WriteLine(
                    $"Dimensions: {string.Join(", ", input.Value.Dimensions)}"
                );
            }

            Console.WriteLine("===== MODEL OUTPUTS =====");

            foreach (var output in _session.OutputMetadata)
            {
                Console.WriteLine($"Name: {output.Key}");
                Console.WriteLine(
                    $"Dimensions: {string.Join(", ", output.Value.Dimensions)}"
                );
            }
        }

        // Inspect model class names and other metadata
        public void InspectClassNames()
        {
            Console.WriteLine("===== MODEL METADATA =====");

            foreach (var item in _session.ModelMetadata.CustomMetadataMap)
            {
                Console.WriteLine($"{item.Key}: {item.Value}");
            }
        }
    }
}
