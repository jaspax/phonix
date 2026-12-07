using System.Collections.Generic;

namespace Phonix
{
    public class RuleContext
    {
        // A copy, whose variables can be bound without binding this one's
        public RuleContext Clone()
        {
            var clone = new RuleContext();
            if (_variableFeatures != null)
            {
                clone._variableFeatures = new Dictionary<Feature, FeatureValue>(_variableFeatures);
            }
            if (_variableNodes != null)
            {
                clone._variableNodes = new Dictionary<NodeFeature, IEnumerable<FeatureValue>>(_variableNodes);
            }
            return clone;
        }

        private Dictionary<Feature, FeatureValue> _variableFeatures;
        private Dictionary<NodeFeature, IEnumerable<FeatureValue>> _variableNodes;

        public Dictionary<Feature, FeatureValue> VariableFeatures
        {
            get
            {
                if (_variableFeatures == null)
                {
                    _variableFeatures = new Dictionary<Feature, FeatureValue>();
                }
                return _variableFeatures;
            }
        }

        public Dictionary<NodeFeature, IEnumerable<FeatureValue>> VariableNodes
        {
            get
            {
                if (_variableNodes == null)
                {
                    _variableNodes = new Dictionary<NodeFeature, IEnumerable<FeatureValue>>();
                }
                return _variableNodes;
            }
        }
    }
}
