using System;
using System.Collections.Generic;

namespace PointNSheep.BakuEngine.Dialogue
{
	public class DialogueLine
	{
		private readonly Dictionary<string, string> _values;
 
		internal DialogueLine(Dictionary<string, string> values)
		{
			_values = values;
		}
 
		public IEnumerable<string> Columns => _values.Keys;
		
		public string this[string column]
		{
			get => _values.TryGetValue(column, out var value) ? value : string.Empty;
			set => _values[column] = value;
		}
 
		public bool ContainsColumn(string column)
		{
			return _values.ContainsKey(column);
		}
 
	}
}