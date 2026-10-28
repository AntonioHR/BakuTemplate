using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Dialogue
{
	public class BlurbGroup : MonoBehaviour
	{
		[SerializeField] private float discardTime = 3;
		
		[Inject]
		private IBlurbRunner _blurbRunner;

		private BlurbRequest _activeRequest;
		private readonly List<BlurbRequest> _awaitingRequests = new List<BlurbRequest>();

		private IEnumerable<BlurbRequest> AllRequests =>
			_activeRequest == null ? _awaitingRequests : _awaitingRequests.Append(_activeRequest);
		public void BlurbTriggered(string nodeId, int priority, bool interrupt, bool insistent)
		{
			PnSDebugging.Log($"New Trigger for Blurb Node {nodeId}", gameObject, category:"Dialogue");
			BlurbRequest existing = AllRequests.FirstOrDefault(r => r.ID == nodeId);
			if (existing != null)
			{
				if (existing.Priority < priority)
				{
					existing.ResetTime();
					existing.Priority = priority;
					Refresh();
				} else if (existing.Priority == priority)
				{
					existing.ResetTime();
				}
				else
				{
					PnSDebugging.Log($"Blurb {nodeId} is already in the queue with priority {existing.Priority}, ignoring", category:"Dialogue");
				}
			}
			else
			{
				_awaitingRequests.Add(new BlurbRequest(nodeId, priority, interrupt, insistent));
				Refresh();
			}
		}

		private void Refresh()
		{
			if (this == null)
			{
				PnSDebugging.Log($"Ignoring refresh because blurb group is detected", category:"Dialogue", obj:this);
				return;
			}

			_awaitingRequests.RemoveAll(r => r.TimeAlive > discardTime);
			var next = GetNextRequest();
			if (next != null)
			{
				_awaitingRequests.Remove(next);
				_activeRequest = next;
				RunRequest(next).FireAndForget();
			}
		}

		private async Awaitable RunRequest(BlurbRequest request)
		{
			await _blurbRunner.RunBlurb(request.ID, replaceIfBusy: true);
			if (request == _activeRequest)
			{
				_activeRequest = null;
				Refresh();
			}
		}

		private BlurbRequest GetNextRequest()
		{
			if (_activeRequest == null && _awaitingRequests.Any())
			{
				return GetTopRequest();
			} else if (_activeRequest != null && _awaitingRequests.Any())
			{
				return GetTopInterruptingRequest();
			}
			return null;
		}

		private BlurbRequest GetTopInterruptingRequest()
		{
			return _awaitingRequests.Where(r => r.Priority > _activeRequest.Priority && r.Interrupt)
				.WithMaxValue(r => r.Priority);
		}

		private BlurbRequest GetTopRequest()
		{
			return _awaitingRequests.WithMaxValue(r => r.Priority);
		}
		
	}
}