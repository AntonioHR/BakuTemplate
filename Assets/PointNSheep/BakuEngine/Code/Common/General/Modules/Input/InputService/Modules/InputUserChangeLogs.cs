using System;
using PointNSheep.BakuEngine.Debugging;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;
using Zenject;

namespace PointNSheep.BakuEngine.Input
{
	public class InputUserChangeLogs : IDisposable
	{
		[Inject]
		private void Init()
		{
			InputUser.onChange += OnInputUserChange;
		}

		public void Dispose()
		{
			InputUser.onChange -= OnInputUserChange;
		}
        
		private void OnInputUserChange(InputUser user, InputUserChange change, InputDevice device)
		{
			PnSDebugging.Log($"User {user.id} - event: {change} - device: {device}", category:"Input", color:Color.softRed);
		}
	}
}