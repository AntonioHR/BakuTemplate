using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Debugging;
using UnityEditor;
using UnityEngine;
using XNode;
using Debug = System.Diagnostics.Debug;

namespace PointNSheep.BakuEngine.Utils
{
    public static class XNodeExtensions
    {
        public static readonly Color SuccessNodeColor = new Color(.35f, .5f, .38f);
        public static readonly Color ErrorNodeColor = new Color(.48f, .35f, .35f);
        public static readonly Color SelectionNodeColor = new Color(.26f, .35f, .44f);
        
            
        
        public static T SetupStartingNode<T>(this NodeGraph graph) where T: Node
        {    
            T start = graph.nodes.OfType<T>().FirstOrDefault();
            if(start == null)
            {
                start = graph.AddNode<T>();
                
#if UNITY_EDITOR
                AssetDatabase.AddObjectToAsset(start, graph);
                AssetDatabase.ImportAsset(AssetDatabase.GetAssetPath(graph));
#endif
            }
            
            start.name = graph.name;
            start.graph = graph;

            return start;
        }

        public static bool IsNodeOpenInEditor(this Node node)
        {
#if UNITY_EDITOR
            var obj = UnityEditor.Selection.activeObject;
            // if (!(obj is Node || obj is NodeGraph))
            //     return false;

            if (obj == node.graph)
                return true;
            if ((obj as Node)?.graph == node.graph)
                return true;
#endif

            return false;
        }

        public static T FindNode<T>(this NodeGraph graph) where T : Node
        {
            return graph.nodes.OfType<T>().FirstOrDefault();
        }

        public static T FindNode<T>(this NodeGraph graph, Func<T, bool> predicate) where T : Node
        {
            return graph.nodes.OfType<T>().Where(predicate).FirstOrDefault();
        }

        public static T GetOutput<T>(this Node node, string portName)
        {
            var port = node.GetOutputPort(portName);
            PnSDebugging.Assert(port != null, $"No port with name {portName} found", node);
            var cons = port.GetConnections();
                
            return cons.Select(p => p.node).OfType<T>()
                .FirstOrDefault();
        }
        public static T[] GetOutputsArray<T>(this Node node, string portName, bool allowWrongTypeNodes = false)
        {
            var connections = node.GetOutputPort(portName)
                .GetConnections();

            if (!allowWrongTypeNodes)
                Debug.Assert(connections.All(c => c.node is T));

            return connections.Select(p => p.node).OfType<T>()
                    .ToArray();
        }
        public static IEnumerable<T> GetOutputsEnumerable<T>(this Node node, string portName, bool allowWrongTypeNodes = false)
        {
            var connections = node.GetOutputPort(portName)
                .GetConnections();

            if (!allowWrongTypeNodes)
                Debug.Assert(connections.All(c => c.node is T));

            return connections.Select(p => p.node).OfType<T>();
        }

        public static T GetInputNode<T>(this Node node, string portName)
        {
            return node.GetInputPort(portName)
                .GetConnections().Select(p => p.node).OfType<T>()
                .FirstOrDefault();
        }
        public static IEnumerable<T> GetInputNodesEnumerable<T>(this Node node, string portName, bool allowWrongTypeNodes = false)
        {
            var connections = node.GetInputPort(portName)
                .GetConnections();

            if (!allowWrongTypeNodes)
                Debug.Assert(connections.All(c => c.node is T));

            return connections.Select(p => p.node).OfType<T>();
        }

        public static T[] GetPath<T>(this Node node, string nextPortName, string firstPortName = null)where T:Node
        {
            List<T> result = new List<T>();

            T current = node.GetOutput<T>(firstPortName??nextPortName);


            while (current != null)
            {
                result.Add(current);
                current = current.GetOutput<T>(nextPortName);
            }

            return result.ToArray();
        }
        
        public static IEnumerable<T> GetPathEnumerable<T>(this Node node, string nextPortName, string firstPortName = null)where T:Node
        {
            // List<T> result = new List<T>();

            T current = node.GetOutput<T>(firstPortName??nextPortName);


            while (current != null)
            {
                yield return current;
                current = current.GetOutput<T>(nextPortName);
            }
            
        }
    }
}