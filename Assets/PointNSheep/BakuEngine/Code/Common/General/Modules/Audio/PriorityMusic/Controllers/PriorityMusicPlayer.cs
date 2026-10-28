using System;
using System.Collections.Generic;
using FMODUnity;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.Audio.PriorityMusic
{
	public class PriorityMusicPlayer
	{
		private readonly IMusicPlayer _service;
		private readonly SortedSet<Entry> _entries;
		private Observable<Entry> _topEntry;

		public PriorityMusicPlayer(IMusicPlayer service)
		{
			_service = service;
			_entries = new SortedSet<Entry>();
		}

		public RequestHandle Request(EventReference music, int priority)
		{
			var entry = new Entry(music, priority);
			AddEntry(entry);
			return new RequestHandle(()=>RemoveEntry(entry));
		}

		private void RemoveEntry(Entry entry)
		{
			_entries.Remove(entry);
			Refresh();
		}

		private void AddEntry(Entry entry)
		{
			_entries.Add(entry);
			Refresh();
		}

		private void Refresh()
		{
			var max = _entries.Max;
			if (!_topEntry.SetValue(max))
				return;
			
			if(max == null)
				_service.StopMusic();
			else
				_service.PlayMusic(max.Music);	
		}

		private class Entry : IComparable<Entry>
		{
			public readonly EventReference Music;
			private readonly int _priority;

			public Entry(EventReference music, int priority)
			{
				Music = music;
				_priority = priority;
			}

			public int CompareTo(Entry other)
			{
				if (ReferenceEquals(this, other)) return 0;
				if (other is null) return 1;
				return _priority.CompareTo(other._priority);
			}
		}
	}
}