using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using AbsoluteEngine.Presets;
using ExperimentalGame.Features.AI;
using ExperimentalGame.Features.Draw;
using ExperimentalGame.Features.FDev;
using ExperimentalGame.Features.Health;
using ExperimentalGame.Features.Input;
using ExperimentalGame.Features.Misc.TTL;
using ExperimentalGame.Features.Physic;
using ExperimentalGame.Features.Weapon;
using ExperimentalGame.Features.Weapon.Constructor;
using ExperimentalGame.Other;
using Newtonsoft.Json;
using SFML.Base.RealtimeDebug;
using SFML.Graphics;
using SFML.System;
using SFML.Window;
using System.ComponentModel;
using System.Numerics;

namespace ExperimentalGame
{

    internal class Program
    {
        static void Main(string[] args)
        {
            Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);

            /*
            var weapon = new Weapon([
                new WeaponPart {
                    Traits = new() {
                        { WeaponTrait.Урон, WeaponTraitMod.New(10, 1.5) },
                        { WeaponTrait.Скорострельность, WeaponTraitMod.NewMultiplicative(1.5) },
                        { WeaponTrait.Разброс, WeaponTraitMod.NewAdditive(5) },
                    }
                },
                new WeaponPart {
                    Traits = new() {
                        { WeaponTrait.Урон, WeaponTraitMod.NewMultiplicative(1.1) },
                        { WeaponTrait.КолвоСнарядов, WeaponTraitMod.NewMultiplicative(1.5) },
                        { WeaponTrait.Отдача, WeaponTraitMod.NewMultiplicative(2) },
                    }
                }
            ]);
            */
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
                

            //var enemy = SpawnSupport.Enemy(manager, new Vector2f(200, 200), TimeSpan.Zero);
            //var enemy2 = SpawnSupport.Enemy(manager, new Vector2f(500, 500), TimeSpan.Zero);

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
