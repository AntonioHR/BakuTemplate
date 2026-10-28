using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace PointNSheep.BakuEngine.UI.Tooltips {
    public interface ITooltipInfo {
        public string Title { get; }
        public string Content { get; }
        public List<string> Tags { get; }
    }

    [Serializable]
    public class CustomTooltipInfo : ITooltipInfo {
        [SerializeField] private string title;
        [SerializeField] private string content;
        [SerializeField] private List<string> tags;

        public CustomTooltipInfo() { }
        public CustomTooltipInfo(string title, string content, List<string> tags) {
            this.title = title;
            this.content = content;
            this.tags = tags;
        }


        public string Title => title;

        public string Content => content;

        public List<string> Tags => tags;
    }
    [Serializable]
    public class LocalizedTooltipInfo : ITooltipInfo {
        [SerializeField] private LocalizedString title;
        [SerializeField] private LocalizedString content;
        [SerializeField] private List<string> tags;


        public string Title => title.IsEmpty ? string.Empty : title.GetLocalizedString();

        public string Content => content.GetLocalizedString();

        public List<string> Tags => tags;
    }
}
