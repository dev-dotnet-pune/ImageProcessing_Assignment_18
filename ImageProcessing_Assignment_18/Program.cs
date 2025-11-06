using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
//using static System.Net.Mime.MediaTypeNames;

namespace ParallelImageResize
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputFolder = @"C:\Users\Dev.Govani\source\repos\ImageProcessing_Assignment_18\ImageProcessing_Assignment_18\InputImage";
            string outputFolder = @"C:\Users\Dev.Govani\source\repos\ImageProcessing_Assignment_18\ImageProcessing_Assignment_18\OutputImage";
            int thumbWidth = 200;
            int thumbHeight = 200;

            Directory.CreateDirectory(outputFolder);

            var exts = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

            var files = Directory.GetFiles(inputFolder, "*.*", SearchOption.TopDirectoryOnly)
                                 .Where(f => exts.Contains(Path.GetExtension(f).ToLower()))
                                 .ToList();

            Console.WriteLine($"Found {files.Count} images. Processing...");

            var sw = System.Diagnostics.Stopwatch.StartNew();

            Parallel.ForEach(files, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, file =>
            {
                try
                {
                    string fileName = Path.GetFileNameWithoutExtension(file);
                    string outPath = Path.Combine(outputFolder, fileName + "_thumb.jpg");

                    using (var src = Image.FromFile(file))
                    {
                        var (newW, newH) = CalculateNewSize(src.Width, src.Height, thumbWidth, thumbHeight);
                        using (var bmp = new Bitmap(newW, newH))
                        using (var g = Graphics.FromImage(bmp))
                        {
                            g.CompositingQuality = CompositingQuality.HighQuality;
                            g.SmoothingMode = SmoothingMode.HighQuality;
                            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

                            g.DrawImage(src, 0, 0, newW, newH);
                            bmp.Save(outPath, ImageFormat.Jpeg);
                        }
                    }

                    Console.WriteLine($"Created thumbnail: {Path.GetFileName(file)}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing {file}: {ex.Message}");
                }
            });

            sw.Stop();
            Console.WriteLine($"Done! Total time: {sw.Elapsed.TotalSeconds:F2}s");
        }

        static (int width, int height) CalculateNewSize(int srcW, int srcH, int maxW, int maxH)
        {
            double ratio = Math.Min((double)maxW / srcW, (double)maxH / srcH);
            int w = (int)(srcW * ratio);
            int h = (int)(srcH * ratio);
            return (w, h);
        }
    }
}
