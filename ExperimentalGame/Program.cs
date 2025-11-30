using AbsoluteEngine.Action;
using AbsoluteEngine.Entity;
using AbsoluteEngine.Mechanism;
using ExperimentalGame.Components;
using ExperimentalGame.Features.AI;
using ExperimentalGame.Features.Draw;
using ExperimentalGame.Features.FDev;
using ExperimentalGame.Features.Health;
using ExperimentalGame.Features.Input;
using ExperimentalGame.Features.Misc.TTL;
using ExperimentalGame.Features.Physic;
using ExperimentalGame.Features.Weapon;
using ExperimentalGame.Other;
using SFML.Base;
using SFML.Base.RealtimeDebug;
using SFML.Graphics;
using SFML.System;
using SFML.Window;
using System.ComponentModel;
using System.Numerics;
using static SFML.Graphics.Text;

namespace ExperimentalGame
{

    public static class C
    {
        public const string DEFAULT_FONT = "DefaultFont";
        public const string DEBUG_FONT = "DebugFont";

        public static readonly Color ColorRB02 = DrawHelper.FromTo(Color.Red, Color.Blue, 0.2f);
        public static readonly Color ColorRB04 = DrawHelper.FromTo(Color.Red, Color.Blue, 0.4f);
        public static readonly Color ColorRB06 = DrawHelper.FromTo(Color.Red, Color.Blue, 0.6f);
        public static readonly Color ColorRB08 = DrawHelper.FromTo(Color.Red, Color.Blue, 0.8f);

        public static readonly Color ColorRG02 = DrawHelper.FromTo(Color.Red, Color.Green, 0.2f);
        public static readonly Color ColorRG04 = DrawHelper.FromTo(Color.Red, Color.Green, 0.4f);
        public static readonly Color ColorRG06 = DrawHelper.FromTo(Color.Red, Color.Green, 0.6f);
        public static readonly Color ColorRG08 = DrawHelper.FromTo(Color.Red, Color.Green, 0.8f);

        public static readonly Color ColorGB02 = DrawHelper.FromTo(Color.Green, Color.Blue, 0.2f);
        public static readonly Color ColorGB04 = DrawHelper.FromTo(Color.Green, Color.Blue, 0.4f);
        public static readonly Color ColorGB06 = DrawHelper.FromTo(Color.Green, Color.Blue, 0.6f);
        public static readonly Color ColorGB08 = DrawHelper.FromTo(Color.Green, Color.Blue, 0.8f);
    }


    public static class SpawnSupport
    {
        public static EntityMutRef Player(IEntityManager manager)
        {
            return manager.AddEntity()
                .PrototypeWith(new Prototypes.Physic
                {
                    Pos = (100, 0),
                    Size = (20, 20)
                })
                .AddOrReplaceComponent(new HasInputControlComponent())
                //.AddOrReplaceComponent(new ActionQueueComponent())
                .AddOrReplaceComponent(new HasActionQueueComponent())
                .AddOrReplaceComponent(new HasAITargetComponent())
                .AddOrReplaceComponent(new ViewTargetComponent(10))
                .AddOrReplaceComponent(new GroupComponent { GroupName = GroupComponent.Players })
                .AddOrReplaceComponent(new WeaponControlComponent
                {
                    RoundsPerMinute = 600
                });
        }

        public static EntityMutRef Custom(IEntityManager manager, Action<EntityRef, IMechanismIterationContext> update)
        {
            return manager.AddEntity()
                .AddOrReplaceComponent(new FDevCustomUpdateComponent
                {
                    Update = update
                });
        }

        public static EntityMutRef Enemy(IEntityManager manager, Vector2f pos, TimeSpan time)
        {
            return manager.AddEntity()
                    .PrototypeWith(new Prototypes.Physic
                    {
                        Pos = pos,
                        Size = (25, 25)
                    })
                    .AddOrReplaceComponent(new HealthComponent(100, 100, time))
                    .AddOrReplaceComponent(new HasAIControlComponent())
                    .AddOrReplaceComponent(new HasActionQueueComponent())
                    .AddOrReplaceComponent(new IsDiesOnProjectileHitComponent())
                    .AddOrReplaceComponent(new AnimatedSimpleComponent(TimeSpan.FromSeconds(1)))
                    .AddOrReplaceComponent(new GroupComponent { GroupName = GroupComponent.DefaultEnemy })
                    .AddOrReplaceComponent(new WeaponControlComponent
                    {
                        RoundsPerMinute = 200
                    });
        }
    
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);

            Console.WriteLine("{0} - {1}", nameof(Shader.IsAvailable), Shader.IsAvailable);
            Console.WriteLine("{0} - {1}", nameof(Shader.IsGeometryAvailable), Shader.IsGeometryAvailable);

            //((Shader)(null)).SetUniformArray()

            var gameState = new GameState()
            {
                Renderer = null,
                Debugger = new RealtimeDebugger((self, input) =>
                {
                    if (input.KeyPressed[Keyboard.Key.F5])
                        self.IsDebugging = !self.IsDebugging;
                    if (input.KeyPressed[Keyboard.Key.F10])
                        self.Next();
                })
                { IsDebugging = false }
            };

            var defaultFont = gameState.ResourceManager.LoadFont(C.DEFAULT_FONT, @".\Resources\roboto.regular.ttf");
            var debugFont = gameState.ResourceManager.LoadFont(C.DEBUG_FONT, @".\Resources\RobotoMono-VariableFont_wght.ttf");

            /*
            if (Shader.IsAvailable && false)
            {
                //var shader = new Shader((string)null, null, null);
                //var shader = new Shader("tsaa2.vert.glsl", null, null);
                var shader = new Shader("tsaa2.vert.glsl", null, "tsaa2.frag.glsl");

                shader.SetUniform("TextureSize", new SFML.Graphics.Glsl.Vec2(800, 600));
                shader.SetUniform("OutputSize", new SFML.Graphics.Glsl.Vec2(800, 600));
                shader.SetUniform("InputSize", new SFML.Graphics.Glsl.Vec2(800, 600));
                shader.SetUniform("FrameDirection", 1);
                shader.SetUniform("FrameCount", 1);
                shader.SetUniform("Texture", Shader.CurrentTexture);
                gameState.RenderStates = new RenderStates(shader);
            }
            */

            var actions = new SequentialMechanismContainer("Main Action Container")
            {
                new SequentialMechanismContainer("Base Input")
                {
                    new InputToVelocityMechanism(() => gameState.Input),
                    new InputToActionMechanism(() => gameState.Input, () => gameState.Mouse),
                    new WeaponControlMechanism(),
                    new AIInputToActionMechanism()
                },

                new FDevCustomUpdateMechanism(),

                new SequentialMechanismContainer("Physics")
                {
                    new VelocityToTurnChangeMechanism(),
                    new VelocityFrictionMechanism(),
                    new PositionTurnChangeMechanism(),
                },

                //new ActionApplyMechanism(),
                new WeaponTargetActionMechanism(),
                new DiesOnProjectileHitMechanism(() => gameState.Debugger),

                new ParallelMechanismContainer("End stuff")
                {
                    new TTLMechanism(),
                    //new FlushActionMechanism(),
                },
            };

            var measure = new MeasureMechanismCasing();

            var drawers = new SequentialMechanismContainer("Base Draw")
            {
                new SimpleRectangeDrawMechanism(() => gameState.Renderer),
                /*
                new SequentialMechanismContainer("Simple Animated")
                {
                    new AnimatedSimpleSupportMechanism(),
                    new AnimatedSimpleMechanism(() => gameState.Renderer),
                },
                */
                new HealthDisplayMechanism(() => gameState.Renderer, () => null),
                new ViewMechanism(() => gameState.Renderer),
                new DrawDebugInformationMechanism(
                    () => gameState.Renderer,
                    () => measure,
                    () => debugFont
                ),
            };
            var manager = gameState.EntityManager;

            var player = SpawnSupport.Player(manager);

            HashSet<EntityId> entityIds = new();
            bool alfaZero = false;

            var switcher = SpawnSupport.Custom(manager, (entityRef, context) =>
            {
                if (gameState.Input.KeyPressed[Keyboard.Key.Space])
                {
                    if (!alfaZero)
                    {
                        alfaZero = true;
                        entityIds.Clear();
                        foreach (var (entity, _) in context.Query<HasAIControlComponent>())
                        {
                            entityIds.Add(entity.EntityId);
                            context.RemoveEntityComponent<HasAIControlComponent>(entity.EntityId);
                        }
                    }
                    else
                    {
                        alfaZero = false;
                        foreach (var entityId in entityIds)
                        {
                            entityIds.Add(entityId);
                            context.AddOrReplaceEntityComponent(entityId, new HasAIControlComponent { });
                        }
                    }
                }
            });

            var spawner = SpawnSupport.Custom(manager, (_, context) =>
            {
                if (gameState.Input.KeyPressed[Keyboard.Key.Enter])
                {
                    foreach (var a in Enumerable.Range(0, 10))
                    {
                        var x = Random.Shared.Next(-1000, 1000);
                        var y = Random.Shared.Next(-1000, 1000);
                        SpawnSupport.Enemy(context, new Vector2f(x, y), context.CurrentTime);
                    }
                }
            });

            var mouseEntity = SpawnSupport.Custom(manager, (e, context) =>
            {
                if (e.TryGetComponent<PositionComponent>(out var pos))
                {
                    pos.Position = gameState.Mouse.InWorld;
                }
            })
                .AddOrReplaceComponent(new PositionComponent((0, 0)))
                .AddOrReplaceComponent(new ViewTargetComponent(3.5f));
                

            var enemy = SpawnSupport.Enemy(manager, new Vector2f(200, 200), TimeSpan.Zero);
            var enemy2 = SpawnSupport.Enemy(manager, new Vector2f(500, 500), TimeSpan.Zero);

            var gameManager = new GameManager(
                gameState,
                new VideoMode(1280, 720),
                actions,
                drawers,
                measure
            );
            gameManager.RenderWindow.SetFramerateLimit(120);
            gameManager.Main();
        }
    }
}
