using System.Collections.Generic;
using System.Linq;
using System.Text;
using Febucci.UI.Effects;
using PointNSheep.BakuEngine.Debugging;
using UnityEngine;
using Yarn.Markup;
using Yarn.Unity;

namespace PointNSheep.Common.Dialogue.Core.Markup
{
	public class TextAnimatorMarkupReplacer : ReplacementMarkupHandler
	{
		public AnimationsDatabase database;
		[SerializeField] private LineProviderBehaviour lineProvider;

		public override ReplacementMarkerResult ProcessReplacementMarker(MarkupAttribute marker, StringBuilder childBuilder,
			List<MarkupAttribute> childAttributes, string localeCode)
		{
			var start = $"[{marker.Name}]";
			var end = $"[/{marker.Name}]";
			childBuilder.Insert(0, start);
			childBuilder.Append(end);
			PnSDebugging.Log($"Text with tags is {childBuilder.ToString()}");
			foreach (var child in childAttributes)
			{
				child.Shift(start.Length);
			}

			return new ReplacementMarkerResult(start.Length + end.Length);
		}
		
		void Start()
		{
			if (lineProvider == null)
			{
				var runner = DialogueRunner.FindRunner(this);
				if (runner == null)
				{
					Debug.LogWarning("Was unable to find a dialogue runner, unable to register the style markup.");
					return;
				}
				lineProvider = (LineProviderBehaviour)runner.LineProvider;
			}

			foreach (var key in database.Data.Where(d=>d?.TagID != null).Select(d=>d.TagID))
			{
				if(!string.IsNullOrEmpty(key))
					lineProvider.RegisterMarkerProcessor(key, this);
			}
		}
	}
}