using System;
using System.Collections;
using System.Collections.Generic;

namespace Phonix
{
    public class FeatureSet : IEnumerable<Feature>
    {
        private Dictionary<string, Feature> _dict = new Dictionary<string, Feature>();

        public event Action<Feature> FeatureDefined;

        public FeatureSet()
        {
            // add null event handlers
            FeatureDefined += (f) => {};
        }

        // Declaring a feature again with the same type does nothing: the
        // first declaration is kept. Declaring it with a different type is an
        // error, since symbols and rules declared in between would keep the
        // old feature, which could no longer be named.
        public void Add(Feature f)
        {
            if (f == null)
            {
                throw new ArgumentNullException("f");
            }
            if (_dict.TryGetValue(f.Name, out var dup))
            {
                if (dup.GetType() != f.GetType())
                {
                    throw new FeatureRedeclaredException(dup, f);
                }
                return;
            }
            _dict.Add(f.Name, f);
            FeatureDefined(f);
        }

        public bool Has<T>(string name) where T: Feature
        {
            return _dict.ContainsKey(name) && _dict[name] is T;
        }

        public T Get<T>(string name) where T: Feature
        {
            if (!_dict.ContainsKey(name))
            {
                throw new FeatureNotFoundException(name);
            }

            T f = _dict[name] as T;
            if (f == null)
            {
                throw new FeatureTypeException(name, typeof(T).Name);
            }

            return f;
        }

#region IEnumerable<Feature> methods

        public IEnumerator<Feature> GetEnumerator()
        {
            return _dict.Values.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

#endregion

    }
}
