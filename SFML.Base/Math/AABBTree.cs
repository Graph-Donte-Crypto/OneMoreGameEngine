using SFML.System;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFML.Base.Math
{

    public interface IAABBTree<T>
    {
        public void Add(T record, AABB aabb);
        public void Remove(T record);
        public IEnumerable<T> Query(AABB aabb);
    }

    
    public class AABBTreeNode<T>(Vector2f divPoint, Vector2f size) : IDisposable
    {
        public Vector2f DivisionPoint = divPoint;
        public Vector2f Size = size;
        public AABB GetAABB() => new(DivisionPoint - Size*2, DivisionPoint + Size*2);
        public HashSet<T> Values = [];

        public AABBTreeNode<T>? LeftUp = default;
        public AABBTreeNode<T>? LeftDown = default;
        public AABBTreeNode<T>? RightUp = default;
        public AABBTreeNode<T>? RightDown = default;
        public void Add(T value, AABB aabb, int c)
        {
            if (c > 50)
            {
                int a = 0;
            }
            var left = aabb.RD.X < DivisionPoint.X;
            var right = aabb.LU.X > DivisionPoint.X;
            var up = aabb.RD.Y < DivisionPoint.Y;
            var down = aabb.LU.Y > DivisionPoint.Y;

            if (left && up)
            {
                LeftUp ??= new(new Vector2f(DivisionPoint.X - Size.X, DivisionPoint.Y - Size.Y), Size / 2);
                LeftUp.Add(value, aabb, c + 1);
            }
            else if (left && down)
            {
                LeftDown ??= new(new Vector2f(DivisionPoint.X - Size.X, DivisionPoint.Y + Size.Y), Size / 2);
                LeftDown.Add(value, aabb, c + 1);
            }
            else if (right && up)
            {
                RightUp ??= new(new Vector2f(DivisionPoint.X + Size.X, DivisionPoint.Y - Size.Y), Size / 2);
                RightUp.Add(value, aabb, c + 1);
            }
            else if (right && down)
            {
                RightDown ??= new(new Vector2f(DivisionPoint.X + Size.X, DivisionPoint.Y + Size.Y), Size / 2);
                RightDown.Add(value, aabb, c + 1);
            }
            else
            {
                Values.Add(value);
            }
        }

        public IEnumerable<AABBTreeNode<T>> Childs()
        {
            if (LeftUp is not null)
                yield return LeftUp;
            if (LeftDown is not null)
                yield return LeftDown;
            if (RightUp is not null)
                yield return RightUp;
            if (RightDown is not null)
                yield return RightDown;
        }

        public IEnumerable<AABBTreeNode<T>> AllChilds()
        {
            foreach (var node in Childs())
            {
                yield return node;
                foreach (var child in node.AllChilds())
                    yield return child;
            }
        }
        public IEnumerable<T> Query(AABB aabb)
        {
            if (!aabb.Overlaps(new AABB(DivisionPoint - Size*2, DivisionPoint + Size*2)))
            {
                yield break;
            }

            foreach (var item in Values)
                yield return item;

            foreach (var node in Childs())
            {
                foreach (var item in node.Query(aabb))
                    yield return item;
            }
        }

        public void Dispose()
        {
            Values.Clear();
            if (LeftUp is not null)
            {
                LeftUp.Dispose();
                LeftUp = null;
            }
            if (LeftDown is not null)
            {
                LeftDown.Dispose();
                LeftDown = null;
            }
            if (RightUp is not null)
            {
                RightUp.Dispose();
                RightUp = null;
            }
            if (RightDown is not null)
            {
                RightDown.Dispose();
                RightDown = null;
            }
            
        }
    }

    public class AABBTree<T> : IAABBTree<T>, IDisposable
    {
        public AABBTreeNode<T> RootNode = new(new(0, 0), new Vector2f(100, 100));
        public int upscaleSign = 1;

        public IEnumerable<AABBTreeNode<T>> AllChilds()
        {
            yield return RootNode;
            foreach (var node in RootNode.AllChilds())
                yield return node;
        }
        public void Add(T record, AABB aabb)
        {
            while (true)
            {
                var bound = RootNode.GetAABB();
                if (aabb.IsIn(bound))
                    break;
                Upscale();
            }
                
            RootNode.Add(record, aabb, 0);
        }

        public void Upscale()
        {
            var newNode = new AABBTreeNode<T>(RootNode.DivisionPoint + RootNode.Size * 2 * upscaleSign, RootNode.Size * 2)
            {
                LeftUp = RootNode
            };
            RootNode = newNode;
            upscaleSign = -upscaleSign;
        }

        public IEnumerable<T> Query(AABB aabb)
            => RootNode.Query(aabb);

        public void Remove(T record)
        {
            throw new NotImplementedException();
        }

        public void Reset()
        {
            var node = new AABBTreeNode<T>(RootNode.DivisionPoint, RootNode.Size);
            RootNode.Dispose();
            RootNode = node;
        }
        public void Dispose()
        {
            RootNode.Dispose();
        }
    }

}
