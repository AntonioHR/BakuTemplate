using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;

namespace PointNSheep.BakuEngine.Dialogue
{
    public class DialogueFile
    {
        private readonly string _readPath;
        private readonly string _writePath;
        private List<DialogueLine> _lines;
        private List<string> _columns;

        public DialogueFile(string readPath, string writePath)
        {
            _readPath = readPath;
            _writePath = writePath;
            _lines = new List<DialogueLine>();
            _columns = new List<string>();
            
            LoadFile();
        }
        
        public IEnumerable<DialogueLine> GetLines()
        {
            return _lines.AsReadOnly();
        }

        public IEnumerable<string> ColumnNames => _columns.AsReadOnly();

        public bool ContainsColumn(string id)
        {
            return _columns.Contains(id);
        }
        public void AddColumn(string id)
        {
            _columns.Add(id);
        }
        public void InsertColumn(string id, int index)
        {
            _columns.Insert(index, id);
        }
        public void RemoveColumn(string id)
        {
            _columns.Remove(id);
        }
        public void Save()
        {
            if (string.IsNullOrEmpty(_writePath))
                throw new InvalidOperationException("Write path cannot be null or empty");

            try
            {
                EnsureFileExists();

                using var writer = new StreamWriter(_writePath);
                using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true
                });
                
                WriteColumnHeaders(csv);
                csv.NextRecord();
                WriteAllLines(csv);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to save dialogue file: {_writePath}", ex);
            }
        }

        #region Helper Functions
        private void LoadFile()
        {
            if (!File.Exists(_readPath))
            {
                // If file doesn't exist, initialize with empty data
                _lines = new List<DialogueLine>();
                _columns = new List<string>();
                return;
            }

            try
            {
                using var reader = new StreamReader(_readPath);
                using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    TrimOptions = TrimOptions.Trim,
                    IgnoreBlankLines = true
                });
                // Read header
                csv.Read();
                csv.ReadHeader();
                _columns = csv.HeaderRecord?.ToList() ?? new List<string>();

                // Read records
                _lines = new List<DialogueLine>();
                while (csv.Read())
                {
                    var rowValues = new Dictionary<string, string>();
                    foreach (var column in _columns)
                    {
                        try
                        {
                            var value = csv.GetField(column);
                            rowValues[column] = value ?? string.Empty;
                        }
                        catch
                        {
                            rowValues[column] = string.Empty;
                        }
                    }
                    _lines.Add(new DialogueLine(rowValues));
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to load dialogue file: {_readPath}", ex);
            }
        }
        private void WriteAllLines(CsvWriter csv)
        {
            foreach (var line in _lines)
            {
                foreach (var column in _columns)
                {
                    var value = line.ContainsColumn(column) ? line[column] : string.Empty;
                    csv.WriteField(value);
                }
                csv.NextRecord();
            }
        }
        private void WriteColumnHeaders(CsvWriter csv)
        {
            foreach (var column in _columns)
            {
                csv.WriteField(column);
            }
        }
        private void EnsureFileExists()
        {
            var directory = Path.GetDirectoryName(_writePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }
        #endregion

    }
}