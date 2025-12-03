using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TerAuto789.Models
{

    public class IdentifierTable
    {
        private class Entry
        {
            public string Name { get; }  
            public Type LexemType { get; set; }  
            public int Scope { get; set; } = 0;  
            public Entry Next { get; set; }  
            public Entry(string name, Type lexemType) { Name = name; LexemType = lexemType; }
        }
        private List<Entry>[] buckets;
        private int count = 0;
        private const float LoadFactor = 0.75f;
        private int size = 16;  

        public IdentifierTable() { buckets = new List<Entry>[size]; for (int i = 0; i < size; i++) buckets[i] = new List<Entry>(); }

        private int GetHash(string key) { return Math.Abs(key.GetHashCode()) % size; }  

        public void Insert(string name, Type lexemType)
        {
            if (count / (float)size > LoadFactor) Rehash();  

            int hash = GetHash(name);
            var list = buckets[hash];
            var existing = list.FirstOrDefault(e => e.Name == name && e.Scope == CurrentScope);  
            if (existing != null)
            {
                existing.LexemType = lexemType;  
                return;
            }
            list.Add(new Entry(name, lexemType));
            count++;
        }

        public Type Lookup(string name, int scope = -1)
        {
            int hash = GetHash(name);
            var list = buckets[hash];
            if (scope == -1) scope = CurrentScope;
            return list.FirstOrDefault(e => e.Name == name && e.Scope <= scope)?.LexemType;  
        }

        private void Rehash()
        {
            size *= 2;
            var oldBuckets = buckets;
            buckets = new List<Entry>[size]; for (int i = 0; i < size; i++) buckets[i] = new List<Entry>();
            count = 0;
            foreach (var list in oldBuckets)
                foreach (var entry in list) Insert(entry.Name, entry.LexemType);
        }

        public int CurrentScope { get; private set; } = 0;  
        public void EnterScope() { CurrentScope++; }
        public void ExitScope() { CurrentScope--; }
    }
}
