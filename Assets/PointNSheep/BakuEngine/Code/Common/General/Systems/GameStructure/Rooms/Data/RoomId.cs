using System;
using TriInspector;

namespace PointNSheep.BakuEngine.GameStructure.Data
{
	[Serializable]
	public struct RoomId : IEquatable<RoomId>
	{
		public string key;

		public static implicit operator RoomId(string key) => new RoomId { key = key };
		public static implicit operator string(RoomId roomId) => roomId.key;
		
		public override string ToString()
		{
			return key;
		}
		
		
		public static bool operator ==(RoomId left, RoomId right)
		{
			return left.key == right.key;
		}

		public static bool operator !=(RoomId left, RoomId right)
		{
			return !(left == right);
		}

		public bool Equals(RoomId other)
		{
			return key == other.key;
		}

		public override bool Equals(object obj)
		{
			return obj is RoomId other && Equals(other);
		}

		public override int GetHashCode()
		{
			return (key != null ? key.GetHashCode() : 0);
		}
	}
}