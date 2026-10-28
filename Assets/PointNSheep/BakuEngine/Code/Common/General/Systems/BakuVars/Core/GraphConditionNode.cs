using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Input;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuVars {

    [Serializable]
    public abstract class GraphConditionNode {
        public abstract IEnumerable<BakuVar> GetVars();
        public abstract bool Evaluate();
    }
    
    #region Basic Nodes
    public class ConditionAssetNode : GraphConditionNode {
        public ConditionGraphAsset asset;

        public override IEnumerable<BakuVar> GetVars() {
            return asset.node.GetVars();
        }
        public override bool Evaluate() {
            return asset.node.Evaluate();
        }
    }

    public abstract class CompositeNode : GraphConditionNode {
        [SerializeReference]
        public GraphConditionNode[] nodes;

        public override IEnumerable<BakuVar> GetVars() {
            return nodes.SelectMany(n => n.GetVars());
        }
    }
    [Serializable]
    public abstract class LeafNode<T> : GraphConditionNode where T:BakuVar {
        public T variable;

        public override IEnumerable<BakuVar> GetVars() {
            return Enumerable.Repeat(variable, 1);
        }
    }
    
    public abstract class LeafNode<TVar, TValue> : GraphConditionNode where TVar:BakuVar<TValue> {
        public TVar variable;
        [SerializeField] private TValue value;

        public override IEnumerable<BakuVar> GetVars() {
            return Enumerable.Repeat(variable, 1);
        }
        public override bool Evaluate() {
            return Compare((TValue)variable.GetRawValue(), value);
        }
        protected abstract bool Compare(TValue varValue, TValue value);
    }
    public class LogicNode : CompositeNode {
        public ComparisonEnums.BooleanOperation operation;
        public override bool Evaluate() {
            return operation.Evaluate(nodes.Select(n => n.Evaluate()).ToArray());
        }
    }
    #endregion

    #region Leaf Nodes
    public class BooleanVarCompareNode : LeafNode<BoolVariable, bool> {
        protected override bool Compare(bool varValue, bool fieldValue) {
            return varValue == fieldValue;
        }
    }
    public class IntVarCompareNode : LeafNode<IntegerVariable, int> {
        public ComparisonEnums.IntegerComparison operation;

        protected override bool Compare(int varValue, int fieldValue) {
            return operation.Evaluate(varValue, fieldValue);
        }
    }
    public class FloatVarCompareNode : LeafNode<FloatVariable, float> {
        public ComparisonEnums.FloatComparison operation;
        protected override bool Compare(float varValue, float fieldValue) {
            return operation.Evaluate(varValue, fieldValue);
        }
    }
    public class NotNullVarCompareNode : LeafNode<BakuVar> {
        public override bool Evaluate() {
            return variable.GetRawValue() != null;
        }
    }
    public class FlagRaisedVarCompareNode : LeafNode<FlagVariable> {
        public enum Mode {
            Raised,
            NotRaised
        }

        public Mode mode;

        private bool Invert => mode == Mode.NotRaised;
        public override bool Evaluate() {
            return Invert ^ ((int)variable.GetRawValue()) > 0;
        }
    }
    public class ControlSchemeIdCompareNode : LeafNode<ControlSchemeIdVar, ControlSchemeId>
    {
        protected override bool Compare(ControlSchemeId varValue, ControlSchemeId value)
        {
            return varValue == value;
        }
    }
    #endregion
}
