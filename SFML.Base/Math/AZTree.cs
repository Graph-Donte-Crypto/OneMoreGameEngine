using SFML.System;

namespace SFML.Base.Math
{
    public record AZValue<T>(T Value, AABB AABB);
    public class AZNode<T>(AABB bounding)
    {
        public AABB Bounding = bounding;
        public Vector2f Center = bounding.Center();
        public Vector2f Size = bounding.Size();
        public List<AZValue<T>> Values = [];
        public const int LimitInOne = 7;

        // (n * (n - 1) / 2) / n > e
        // n-1 / 2 > e
        // n-1 > 2e
        // n > 2e+1
        // n = 7

        public AZNode<T>? LeftUp = null;
        public AZNode<T>? LeftDown = null;
        public AZNode<T>? RightUp = null;
        public AZNode<T>? RightDown = null;
        public bool SimpleNode = true;
        public void Add(AZValue<T> azv)
        {
            Values.Add(azv);
        }

        public void Build()
        {
            if (Values.Count < LimitInOne)
                return;
            SimpleNode = false;

            LeftUp ??= new AZNode<T>(AABB.FromPoints(Bounding.LU, Center));
            LeftDown ??= new AZNode<T>(AABB.FromPoints(Bounding.LD(), Center));
            RightUp ??= new AZNode<T>(AABB.FromPoints(Bounding.RU(), Center));
            RightDown ??= new AZNode<T>(AABB.FromPoints(Bounding.RD, Center));

            List<AZValue<T>> otherValues = [];

            foreach (var value in Values)
            {
                var aabb = value.AABB;
                var left = aabb.RD.X < Center.X;
                var right = aabb.LU.X > Center.X;
                var up = aabb.RD.Y < Center.Y;
                var down = aabb.LU.Y > Center.Y;

                if (left && up)
                    LeftUp.Add(value);
                else if (left && down)
                    LeftDown.Add(value);
                else if (right && up)
                    RightUp.Add(value);
                else if (right && down)
                    RightDown.Add(value);
                else
                    otherValues.Add(value);
            }
            Values.Clear();
            Values = otherValues;

            LeftUp.Build();
            LeftDown.Build();
            RightUp.Build();
            RightDown.Build();

        }

        public IEnumerable<AZNode<T>> Childs()
        {
            return SimpleNode ? [] : [LeftUp!, LeftDown!, RightUp!, RightDown!];
        }

        public IEnumerable<AZNode<T>> AllChilds()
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
            if (!aabb.Overlaps(Bounding))
                yield break;

            foreach (var item in Values)
                yield return item.Value;

            if (SimpleNode)
                yield break;

            IEnumerable<AZNode<T>> nodes = [LeftUp!, LeftDown!, RightUp!, RightDown!];

            foreach (var node in nodes)
                foreach (var luItem in node.Query(aabb))
                    yield return luItem;
        }
    }


    public class AZTree<T>
    {
        public AZTree() : this(AABB.FromPoints((0, 0), (100, 100))) { }
        public AZTree(AABB root)
        {
            RootNode = new(root);
        }

        public AZNode<T> RootNode;
        public int upscaleSign = 1;

        public void Add(T data, AABB aabb)
        {
            var record = new AZValue<T>(data, aabb);

            while (!aabb.IsIn(RootNode.Bounding))
                Upscale();

            RootNode.Add(record);
        }

        public void Upscale()
        {
            var aabbRoot = RootNode.Bounding;
            AABB aabb;
            AZNode<T> newNode;
            if (upscaleSign == 1)
            {
                aabb = new(aabbRoot.LU, (aabbRoot.RD - aabbRoot.LU) * 2 + aabbRoot.LU);
                newNode = new AZNode<T>(aabb)
                {
                    LeftUp = RootNode
                };
            }
            else
            {
                aabb = new((aabbRoot.LU - aabbRoot.RD) * 2 + aabbRoot.RD, aabbRoot.RD);
                newNode = new AZNode<T>(aabb)
                {
                    RightDown = RootNode
                };
            }

            RootNode = newNode;
            upscaleSign = -upscaleSign;
        }

        public void Build() => RootNode.Build();

        public IEnumerable<T> Query(AABB aabb)
            => RootNode.Query(aabb);
    }

}
