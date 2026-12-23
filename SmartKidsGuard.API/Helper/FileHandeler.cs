using ClosedXML.Excel;
using Microsoft.AspNetCore.Hosting;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Service_Response_Model;
using System.Text.RegularExpressions;

namespace SmartKidsGuard.API.Helper
{
    public enum ImageFolder
    {
        children,
        parents
    }
    public static class FileHandeler
    {
        public static List<Device> DevicesParseCsv(Stream stream)
        {
            var devices = new List<Device>();

            using var reader = new StreamReader(stream);
            string? line;
            bool isFirstRow = true;

            while ((line = reader.ReadLine()) != null)
            {
                if (isFirstRow)
                {
                    isFirstRow = false; // Skip header
                    continue;
                }

                var values = line.Split(',');

                if (values.Length < 2)
                    continue;

                devices.Add(new Device
                {
                    SerialNumber = values[0].Trim(),
                    DeviceIdentifier = values[1].Trim()
                });
            }

            return devices;
        }
        public static List<Device> DevicesParseExcel(Stream stream)
        {
            var devices = new List<Device>();

            using var workbook = new ClosedXML.Excel.XLWorkbook(stream);
            var worksheet = workbook.Worksheet(1);

            var rows = worksheet.RangeUsed().RowsUsed().Skip(1); // Skip header

            foreach (var row in rows)
            {
                var serial = row.Cell(1).GetValue<string>();
                var identifier = row.Cell(2).GetValue<string>();

                if (string.IsNullOrWhiteSpace(serial) || string.IsNullOrWhiteSpace(identifier))
                    continue;

                devices.Add(new Device
                {
                    SerialNumber = serial.Trim(),
                    DeviceIdentifier = identifier.Trim()
                });
            }

            return devices;
        }

        public static XLWorkbook GenerateDevicesWorkbook(IReadOnlyList<Device> devices)
        {
            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Devices");

            worksheet.Cell(1, 1).Value = "SerialNumber";
            worksheet.Cell(1, 2).Value = "DeviceIdentifier";

            int row = 2;

            foreach (var device in devices)
            {
                worksheet.Cell(row, 1).Value = device.SerialNumber;
                worksheet.Cell(row, 2).Value = device.DeviceIdentifier;
                row++;
            }

            return workbook;
        }
        public static string SaveExcelFile(XLWorkbook workbook, IWebHostEnvironment env, string fileName)
        {
            var folder = Path.Combine(env.WebRootPath, "schoolsDevices");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var fullPath = Path.Combine(folder, fileName);

            workbook.SaveAs(fullPath);

            return $"/schoolsDevices/{fileName}";
        }
        public static string GetFullUrl (IConfiguration configuration,string url)
        {
            var baseUrl = configuration["AppSettings:BaseUrl"] ?? string.Empty;
            var fullUrl = $"{baseUrl}{url}";
            return fullUrl;
        }
        public static async Task<string> SaveImageAsync(IFormFile image, IWebHostEnvironment env, ImageFolder folder)
        {
            if (image.Length > 5 * 1024 * 1024)
            {
                throw new Exception("Image size must not exceed 5MB.");
            }

            var allowedTypes = new[] { "image/jpeg", "image/png", "image/webp" };

            if (!allowedTypes.Contains(image.ContentType))
            {
                throw new Exception("Only JPG, PNG, and WEBP images are allowed.");
            }

            var extension = Path.GetExtension(image.FileName);
            var fileName = $"{Guid.NewGuid()}{extension}";

            var uploadsFolder = Path.Combine(env.WebRootPath, "uploads", folder.ToString());

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            return $"/uploads/{folder.ToString()}/{fileName}";
        }
        public static void DeleteImageIfExists(string imageUrl, IWebHostEnvironment env)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return;

            var imagePath = Path.Combine(
                env.WebRootPath,
                imageUrl.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString())
            );

            if (System.IO.File.Exists(imagePath))
                System.IO.File.Delete(imagePath);
        }


        public static List<RFIDReader> ReadersParseCsv(Stream stream)
        {
            var readers = new List<RFIDReader>();

            using var reader = new StreamReader(stream);
            string? line;
            bool isFirstRow = true;

            while ((line = reader.ReadLine()) != null)
            {
                if (isFirstRow)
                {
                    isFirstRow = false; // Skip header
                    continue;
                }

                var values = line.Split(',');

                if (values.Length < 2)
                    continue;

                readers.Add(new RFIDReader
                {
                    SerialNumber = values[0].Trim(),
                    ReaderIdentifier = values[1].Trim()
                });
            }

            return readers;
        }
        public static List<RFIDReader> ReadersParseExcel(Stream stream)
        {
            var readers = new List<RFIDReader>();

            using var workbook = new ClosedXML.Excel.XLWorkbook(stream);
            var worksheet = workbook.Worksheet(1);

            var rows = worksheet.RangeUsed().RowsUsed().Skip(1); // Skip header

            foreach (var row in rows)
            {
                var serial = row.Cell(1).GetValue<string>();
                var identifier = row.Cell(2).GetValue<string>();

                if (string.IsNullOrWhiteSpace(serial) || string.IsNullOrWhiteSpace(identifier))
                    continue;

                readers.Add(new RFIDReader
                {
                    SerialNumber = serial.Trim(),
                    ReaderIdentifier = identifier.Trim()
                });
            }

            return readers;
        }
        public static XLWorkbook GenerateReadersWorkbook(IReadOnlyList<RFIDReader> readers)
        {
            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Readers");

            worksheet.Cell(1, 1).Value = "SerialNumber";
            worksheet.Cell(1, 2).Value = "ReaderIdentifier";
            worksheet.Cell(1, 3).Value = "Type";

            int row = 2;

            foreach (var reader in readers)
            {
                worksheet.Cell(row, 1).Value = reader.SerialNumber;
                worksheet.Cell(row, 2).Value = reader.ReaderIdentifier;
                worksheet.Cell(row, 3).Value = reader.RFIDReaderLocationType.ToString();
                row++;
            }

            return workbook;
        }
        public static string SaveReadersExcelFile(XLWorkbook workbook, IWebHostEnvironment env, string fileName)
        {
            var folder = Path.Combine(env.WebRootPath, "schoolsReaders");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var fullPath = Path.Combine(folder, fileName);

            workbook.SaveAs(fullPath);

            return $"/schoolsReaders/{fileName}";
        }
    }
}
