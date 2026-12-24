using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MinezonePathfinder.Core.Board;
using MinezonePathfinder.Core.Campaign;

namespace MinezonePathfinder.Rendering;

/// <summary>
/// The place where a mission happens: ground, a road and objects around the board, plus the look
/// of the blocked squares. It is decoration only. Inside the board, large objects appear on
/// blocked squares and nowhere else, so scenery can never be mistaken for a clue.
/// </summary>
public sealed class SceneryArt
{
    private const float RoadWidth = 34f;
    private const float LargestProp = 150f;
    private const float SmallestProp = 60f;

    private static readonly Color Dark = new(40, 36, 32);
    private static readonly Color Wood = new(122, 84, 50);
    private static readonly Color Stone = new(132, 130, 124);
    private static readonly Color StoneDark = new(94, 92, 88);
    private static readonly Color Leaf = new(66, 104, 52);
    private static readonly Color LeafLight = new(90, 132, 66);
    private static readonly Color Canvas = new(134, 128, 84);
    private static readonly Color Olive = new(84, 92, 60);
    private static readonly Color Wall = new(214, 200, 172);
    private static readonly Color Roof = new(160, 74, 52);
    private static readonly Color Lamp = new(255, 214, 110);

    private readonly Scenery _scenery;
    private readonly BoardLayout _layout;
    private readonly Rectangle _area;
    private readonly float _startY;
    private readonly float _goalY;
    private readonly List<Placement> _placements = new();

    /// <summary>Chooses where everything goes. The same map always gets the same scenery.</summary>
    /// <param name="scenery">Which place.</param>
    /// <param name="layout">Where the board is.</param>
    /// <param name="field">The map: the road leads to its start and leaves from its destination.</param>
    /// <param name="screenWidth">Virtual screen width.</param>
    /// <param name="seed">Seed of the arrangement.</param>
    public SceneryArt(Scenery scenery, BoardLayout layout, Minefield field, int screenWidth, int seed)
    {
        _scenery = scenery;
        _layout = layout;
        _area = new Rectangle(0, BoardLayout.HudHeight, screenWidth, BoardLayout.MessageTop - 4 - BoardLayout.HudHeight);
        _startY = layout.CenterOf(field.Start).Y;
        _goalY = layout.CenterOf(field.Goal).Y;

        var random = new Random(seed);
        var props = PropsOf(scenery);
        FillMargin(0f, layout.Bounds.Left, _startY, props, 0, random);
        FillMargin(layout.Bounds.Right, screenWidth, _goalY, props, props.Length / 2, random);
    }

    private delegate void Prop(Renderer renderer, Vector2 center, float size);

    /// <summary>Draws the surroundings. Call it before the board, which covers the middle.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="night">True to darken everything and light the windows.</param>
    public void Draw(Renderer renderer, bool night)
    {
        renderer.FillRect(_area, GroundOf(_scenery));
        DrawRoad(renderer);
        foreach (var placement in _placements)
        {
            placement.Prop(renderer, placement.Center, placement.Size);
        }

        if (!night)
        {
            return;
        }

        renderer.FillRect(_area, new Color(8, 12, 26) * 0.6f);
        foreach (var placement in _placements)
        {
            // Windows go on top of the darkness: that is what makes them look lit.
            if (placement.Prop == House || placement.Prop == Clinic)
            {
                DrawWindows(renderer, placement.Center, placement.Size, Lamp);
            }
            else if (placement.Prop == Campfire)
            {
                renderer.FillCircle(placement.Center, placement.Size * 0.4f, new Color(255, 150, 50) * 0.2f);
                Campfire(renderer, placement.Center, placement.Size);
            }
        }
    }

    /// <summary>
    /// Draws a blocked square. The dark plate and its border are the same everywhere, so "you
    /// cannot walk here" reads the same in every place; only the object on it changes.
    /// </summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="area">Area of the square.</param>
    /// <param name="scenery">Which place.</param>
    /// <param name="variant">Any number; it picks one of the objects of the place.</param>
    public static void DrawBlock(Renderer renderer, Rectangle area, Scenery scenery, int variant)
    {
        renderer.FillRect(area, new Color(58, 58, 56));
        renderer.DrawRectOutline(area, new Color(30, 30, 28), Math.Max(2, area.Width / 18));
        var blocks = BlocksOf(scenery);
        blocks[Math.Abs(variant) % blocks.Length](renderer, area.Center.ToVector2(), area.Width * 0.84f);
    }

    /// <summary>
    /// Small marks on plain soil. They depend only on the position, never on what is hidden
    /// there, and stay in the corners, away from the number.
    /// </summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="area">Area of the square.</param>
    /// <param name="variant">Number made from the position of the square.</param>
    public static void DrawSoilDetail(Renderer renderer, Rectangle area, int variant)
    {
        var unit = area.Width;
        var corner = new Vector2(area.X + unit * (variant % 2 == 0 ? 0.17f : 0.83f), area.Y + unit * (variant / 2 % 2 == 0 ? 0.2f : 0.84f));
        switch (variant / 4 % 5)
        {
            case 0:
                for (var i = -1; i <= 1; i++)
                {
                    renderer.DrawLine(corner, corner + new Vector2(i * unit * 0.05f, -unit * 0.1f), MathF.Max(1f, unit * 0.025f), Leaf * 0.8f);
                }

                break;
            case 1:
                renderer.FillCircle(corner, unit * 0.035f, StoneDark * 0.7f);
                renderer.FillCircle(corner + new Vector2(unit * 0.07f, unit * 0.02f), unit * 0.025f, StoneDark * 0.7f);
                break;
        }
    }

    private static Prop[] PropsOf(Scenery scenery) => scenery switch
    {
        Scenery.TrainingCamp => new Prop[] { Tent, Sandbags, Target, Tent, Tree, Target },
        Scenery.Village => new Prop[] { House, Tree, Well, House, Fence, House },
        Scenery.RuinedTown => new Prop[] { RuinedBuilding, Rubble, RuinedBuilding, Clinic, RuinedBuilding, DeadTree },
        Scenery.OpenField => new Prop[] { Tree, Trench, Tree, Sandbags, Bush, Tree },
        Scenery.ShelledWoods => new Prop[] { DeadTree, ShellHole, DeadTree, ShellHole, DeadTree, Rock },
        Scenery.Depot => new Prop[] { Shed, Barrels, Crates, Shed, Crates, Barrels },
        Scenery.RadioPost => new Prop[] { Antenna, Truck, Tent, Antenna, Truck, Sandbags },
        Scenery.DropZone => new Prop[] { Parachute, Tree, Parachute, Plane, Parachute, Bush },
        Scenery.RockyGround => new Prop[] { Rock, FallenPole, Rock, Bush, Rock, FallenPole },
        Scenery.NightVillage => new Prop[] { House, Fence, House, Tree, House, Well },
        Scenery.DryLand => new Prop[] { DeadTree, Rock, Tent, Campfire, DeadTree, Rock },
        Scenery.BorderValley => new Prop[] { Mountain, Tree, House, BorderPost, Mountain, Truck },
        _ => throw new ArgumentOutOfRangeException(nameof(scenery), scenery, "Unknown scenery."),
    };

    private static Prop[] BlocksOf(Scenery scenery) => scenery switch
    {
        Scenery.TrainingCamp => new Prop[] { Sandbags },
        Scenery.Village or Scenery.NightVillage => new Prop[] { RuinedHouse, RuinedHouse, Rubble },
        Scenery.RuinedTown => new Prop[] { RuinedBuilding, RuinedHouse, Rubble },
        Scenery.OpenField => new Prop[] { Rock, Sandbags, Rubble },
        Scenery.ShelledWoods => new Prop[] { Rock, Rubble },
        Scenery.Depot => new Prop[] { Barrels, Rubble },
        Scenery.RadioPost => new Prop[] { Truck, Sandbags },
        Scenery.DropZone => new Prop[] { Rock, Truck },
        Scenery.RockyGround or Scenery.DryLand => new Prop[] { Rock },
        Scenery.BorderValley => new Prop[] { Rubble, Rock, RuinedHouse },
        _ => throw new ArgumentOutOfRangeException(nameof(scenery), scenery, "Unknown scenery."),
    };

    private static Color GroundOf(Scenery scenery) => scenery switch
    {
        Scenery.RuinedTown or Scenery.Depot => new Color(104, 102, 92),
        Scenery.ShelledWoods => new Color(96, 86, 68),
        Scenery.RockyGround => new Color(112, 104, 86),
        Scenery.DryLand => new Color(150, 122, 82),
        Scenery.OpenField or Scenery.BorderValley => new Color(96, 122, 70),
        _ => new Color(100, 114, 72),
    };

    /// <summary>Puts objects above and below the road of one margin, in one or two columns.</summary>
    private void FillMargin(float left, float right, float roadY, Prop[] props, int firstProp, Random random)
    {
        const float gap = 10f;
        var width = right - left - 2f * gap;
        var columns = width >= 2f * SmallestProp + 60f ? 2 : 1;
        var size = MathF.Min(LargestProp, width / columns);
        var next = firstProp;
        foreach (var (top, bottom) in new[] { (_area.Top + gap, roadY - RoadWidth / 2f - 6f), (roadY + RoadWidth / 2f + 6f, _area.Bottom - gap) })
        {
            var rows = (int)((bottom - top) / size);
            for (var row = 0; row < rows; row++)
            {
                for (var column = 0; column < columns; column++)
                {
                    // A little disorder, inside the slot so that nothing touches the board.
                    var scale = 0.78f + (float)random.NextDouble() * 0.16f;
                    var room = size * (1f - scale) / 2f;
                    var jitter = new Vector2((float)random.NextDouble() * 2f - 1f, (float)random.NextDouble() * 2f - 1f) * room;
                    var center = new Vector2(
                        left + gap + (column + 0.5f) * width / columns,
                        top + (row + 0.5f) * (bottom - top) / rows);
                    _placements.Add(new Placement(props[next % props.Length], center + jitter, size * scale));
                    next++;
                }
            }
        }
    }

    /// <summary>The road the operator came by, and the one waiting on the other side.</summary>
    private void DrawRoad(Renderer renderer)
    {
        var bounds = _layout.Bounds;
        foreach (var (left, right, y) in new[] { (0f, (float)bounds.Left, _startY), ((float)bounds.Right, (float)_area.Right, _goalY) })
        {
            renderer.FillRect(left, y - RoadWidth / 2f, right - left, RoadWidth, new Color(156, 136, 100));
            foreach (var side in new[] { -0.22f, 0.22f })
            {
                renderer.FillRect(left, y + side * RoadWidth - 2f, right - left, 4f, new Color(128, 110, 80));
            }
        }
    }

    // --- Objects. All of them are drawn around a center, inside a square of the given size. ---
    private static void House(Renderer renderer, Vector2 c, float s)
    {
        Box(renderer, c, s, -0.36f, -0.06f, 0.72f, 0.5f, Wall);
        Box(renderer, c, s, 0.2f, -0.44f, 0.1f, 0.26f, StoneDark);
        Triangle(renderer, c + new Vector2(0f, -0.4f * s), 0.36f * s, 0.46f * s, Roof);
        Box(renderer, c, s, -0.07f, 0.16f, 0.15f, 0.28f, Wood);
        DrawWindows(renderer, c, s, new Color(92, 122, 140));
    }

    private static void DrawWindows(Renderer renderer, Vector2 c, float s, Color glass)
    {
        foreach (var x in new[] { -0.28f, 0.14f })
        {
            Box(renderer, c, s, x, 0.04f, 0.14f, 0.14f, glass);
            Box(renderer, c, s, x + 0.06f, 0.04f, 0.02f, 0.14f, Dark);
        }
    }

    private static void Clinic(Renderer renderer, Vector2 c, float s)
    {
        Box(renderer, c, s, -0.42f, -0.24f, 0.84f, 0.68f, new Color(228, 226, 216));
        Box(renderer, c, s, -0.45f, -0.3f, 0.9f, 0.08f, StoneDark);
        Box(renderer, c, s, -0.08f, 0.2f, 0.16f, 0.24f, Wood);

        // A green cross: the red one is a protected emblem.
        Box(renderer, c, s, -0.03f, -0.19f, 0.06f, 0.2f, new Color(50, 150, 80));
        Box(renderer, c, s, -0.1f, -0.12f, 0.2f, 0.06f, new Color(50, 150, 80));
        DrawWindows(renderer, c, s, new Color(92, 122, 140));
    }

    private static void RuinedHouse(Renderer renderer, Vector2 c, float s)
    {
        Box(renderer, c, s, -0.4f, -0.1f, 0.8f, 0.5f, new Color(176, 164, 140));
        renderer.DrawLine(c + new Vector2(-0.44f, -0.08f) * s, c + new Vector2(-0.12f, -0.38f) * s, 0.12f * s, Roof);
        renderer.DrawLine(c + new Vector2(0.44f, -0.08f) * s, c + new Vector2(0.2f, -0.28f) * s, 0.12f * s, Roof);
        Box(renderer, c, s, -0.12f, -0.12f, 0.3f, 0.2f, Dark);
        Box(renderer, c, s, -0.28f, 0.08f, 0.14f, 0.14f, Dark);
        Box(renderer, c, s, 0.06f, 0.14f, 0.16f, 0.26f, Dark);
    }

    private static void RuinedBuilding(Renderer renderer, Vector2 c, float s)
    {
        // Columns of different heights: the broken outline of a block of flats.
        var tops = new[] { -0.36f, -0.44f, -0.2f, -0.3f, -0.02f };
        for (var i = 0; i < tops.Length; i++)
        {
            Box(renderer, c, s, -0.4f + i * 0.16f, tops[i], 0.165f, 0.44f - tops[i], i % 2 == 0 ? Stone : new Color(146, 142, 132));
            for (var y = tops[i] + 0.08f; y < 0.3f; y += 0.18f)
            {
                Box(renderer, c, s, -0.37f + i * 0.16f, y, 0.09f, 0.09f, Dark);
            }
        }
    }

    private static void Rubble(Renderer renderer, Vector2 c, float s)
    {
        foreach (var (x, y, size, turn) in new[] { (-0.2f, 0.12f, 0.36f, 0.3f), (0.2f, 0.14f, 0.32f, -0.4f), (0f, -0.12f, 0.34f, 0.7f), (-0.3f, 0.32f, 0.16f, 0.1f), (0.34f, 0.34f, 0.14f, 0.5f) })
        {
            renderer.FillRotatedRect(c + new Vector2(x + 0.015f, y + 0.03f) * s, new Vector2(size, size * 0.7f) * s, turn, Dark);
            renderer.FillRotatedRect(c + new Vector2(x, y) * s, new Vector2(size, size * 0.7f) * s, turn, Stone);
        }
    }

    private static void Tree(Renderer renderer, Vector2 c, float s)
    {
        Box(renderer, c, s, -0.05f, 0.08f, 0.1f, 0.36f, Wood);
        renderer.FillCircle(c + new Vector2(-0.16f, 0f) * s, 0.2f * s, Leaf);
        renderer.FillCircle(c + new Vector2(0.17f, 0.01f) * s, 0.19f * s, Leaf);
        renderer.FillCircle(c + new Vector2(0f, -0.17f) * s, 0.25f * s, Leaf);
        renderer.FillCircle(c + new Vector2(-0.06f, -0.22f) * s, 0.13f * s, LeafLight);
    }

    private static void Bush(Renderer renderer, Vector2 c, float s)
    {
        renderer.FillCircle(c + new Vector2(-0.17f, 0.12f) * s, 0.15f * s, Leaf);
        renderer.FillCircle(c + new Vector2(0.17f, 0.12f) * s, 0.15f * s, Leaf);
        renderer.FillCircle(c + new Vector2(0f, 0.04f) * s, 0.19f * s, LeafLight);
    }

    private static void DeadTree(Renderer renderer, Vector2 c, float s)
    {
        var bark = new Color(62, 50, 42);
        foreach (var (x0, y0, x1, y1, width) in new[]
        {
            (0f, 0.44f, 0.02f, -0.1f, 0.1f), (0.02f, -0.08f, -0.24f, -0.36f, 0.06f), (0.02f, -0.08f, 0.2f, -0.42f, 0.06f),
            (0.01f, 0.1f, 0.3f, -0.08f, 0.05f), (-0.12f, -0.22f, -0.34f, -0.18f, 0.035f), (0.12f, -0.26f, 0.32f, -0.3f, 0.035f),
        })
        {
            renderer.DrawLine(c + new Vector2(x0, y0) * s, c + new Vector2(x1, y1) * s, width * s, bark);
        }
    }

    private static void Tent(Renderer renderer, Vector2 c, float s)
    {
        Triangle(renderer, c + new Vector2(0f, -0.32f * s), 0.66f * s, 0.46f * s, Canvas);
        Triangle(renderer, c + new Vector2(0f, -0.1f * s), 0.44f * s, 0.15f * s, Dark);
        renderer.DrawLine(c + new Vector2(0f, -0.4f) * s, c + new Vector2(0f, -0.3f) * s, 0.03f * s, Wood);
    }

    private static void Sandbags(Renderer renderer, Vector2 c, float s)
    {
        for (var row = 0; row < 3; row++)
        {
            var count = 4 - row;
            for (var i = 0; i < count; i++)
            {
                var bag = c + new Vector2((i - (count - 1) / 2f) * 0.22f, 0.24f - row * 0.17f) * s;
                renderer.FillCircle(bag + new Vector2(-0.035f * s, 0f), 0.09f * s, new Color(150, 128, 88));
                renderer.FillCircle(bag + new Vector2(0.035f * s, 0f), 0.09f * s, new Color(178, 154, 108));
            }
        }
    }

    private static void Target(Renderer renderer, Vector2 c, float s)
    {
        renderer.DrawLine(c + new Vector2(0f, 0f), c + new Vector2(-0.18f, 0.44f) * s, 0.05f * s, Wood);
        renderer.DrawLine(c + new Vector2(0f, 0f), c + new Vector2(0.18f, 0.44f) * s, 0.05f * s, Wood);
        var center = c + new Vector2(0f, -0.1f) * s;
        renderer.FillCircle(center, 0.28f * s, Color.WhiteSmoke);
        renderer.FillCircle(center, 0.2f * s, new Color(60, 90, 140));
        renderer.FillCircle(center, 0.12f * s, Color.WhiteSmoke);
        renderer.FillCircle(center, 0.05f * s, new Color(60, 90, 140));
    }

    private static void Well(Renderer renderer, Vector2 c, float s)
    {
        Box(renderer, c, s, -0.22f, -0.2f, 0.05f, 0.4f, Wood);
        Box(renderer, c, s, 0.17f, -0.2f, 0.05f, 0.4f, Wood);
        Triangle(renderer, c + new Vector2(0f, -0.38f * s), 0.2f * s, 0.32f * s, Roof);
        Box(renderer, c, s, -0.01f, -0.18f, 0.02f, 0.26f, Dark);
        Box(renderer, c, s, -0.26f, 0.12f, 0.52f, 0.26f, Stone);
        Box(renderer, c, s, -0.26f, 0.12f, 0.52f, 0.05f, Dark);
    }

    private static void Fence(Renderer renderer, Vector2 c, float s)
    {
        Box(renderer, c, s, -0.44f, -0.02f, 0.88f, 0.05f, Wood);
        Box(renderer, c, s, -0.44f, 0.14f, 0.88f, 0.05f, Wood);
        for (var i = 0; i < 5; i++)
        {
            Box(renderer, c, s, -0.42f + i * 0.19f, -0.12f, 0.08f, 0.42f, new Color(150, 108, 66));
        }
    }

    private static void Trench(Renderer renderer, Vector2 c, float s)
    {
        var points = new[] { new Vector2(-0.4f, -0.2f), new Vector2(-0.12f, 0.08f), new Vector2(0.14f, -0.12f), new Vector2(0.4f, 0.2f) };
        foreach (var (width, color) in new[] { (0.22f, new Color(136, 114, 78)), (0.12f, Dark) })
        {
            for (var i = 0; i < points.Length; i++)
            {
                renderer.FillCircle(c + points[i] * s, width * s / 2f, color);
                if (i > 0)
                {
                    renderer.DrawLine(c + points[i - 1] * s, c + points[i] * s, width * s, color);
                }
            }
        }
    }

    private static void ShellHole(Renderer renderer, Vector2 c, float s)
    {
        renderer.FillCircle(c, 0.34f * s, new Color(120, 106, 82));
        renderer.FillCircle(c, 0.26f * s, new Color(74, 64, 50));
        renderer.FillCircle(c + new Vector2(0.03f, 0.04f) * s, 0.16f * s, new Color(54, 46, 38));
    }

    private static void Rock(Renderer renderer, Vector2 c, float s)
    {
        renderer.FillCircle(c + new Vector2(-0.12f, 0.08f) * s, 0.27f * s, StoneDark);
        renderer.FillCircle(c + new Vector2(0.17f, 0.12f) * s, 0.22f * s, StoneDark);
        renderer.FillCircle(c + new Vector2(-0.14f, 0.03f) * s, 0.22f * s, Stone);
        renderer.FillCircle(c + new Vector2(0.15f, 0.08f) * s, 0.17f * s, Stone);
        renderer.FillCircle(c + new Vector2(-0.19f, -0.04f) * s, 0.08f * s, new Color(164, 162, 154));
    }

    private static void Shed(Renderer renderer, Vector2 c, float s)
    {
        Triangle(renderer, c + new Vector2(0f, -0.34f * s), 0.22f * s, 0.46f * s, StoneDark);
        Box(renderer, c, s, -0.42f, -0.13f, 0.84f, 0.55f, new Color(116, 128, 130));
        for (var i = 0; i < 6; i++)
        {
            Box(renderer, c, s, -0.36f + i * 0.14f, -0.13f, 0.02f, 0.55f, StoneDark);
        }

        Box(renderer, c, s, -0.2f, 0.04f, 0.4f, 0.38f, new Color(150, 92, 48));
        Box(renderer, c, s, -0.01f, 0.04f, 0.02f, 0.38f, Dark);
    }

    private static void Crates(Renderer renderer, Vector2 c, float s)
    {
        foreach (var (x, y) in new[] { (-0.36f, 0.06f), (0.02f, 0.06f), (-0.17f, -0.3f) })
        {
            Box(renderer, c, s, x, y, 0.35f, 0.35f, Olive);
            Box(renderer, c, s, x, y, 0.35f, 0.04f, Dark);
            Box(renderer, c, s, x, y + 0.31f, 0.35f, 0.04f, Dark);
            Box(renderer, c, s, x + 0.07f, y + 0.15f, 0.21f, 0.05f, Lamp);
        }
    }

    private static void Barrels(Renderer renderer, Vector2 c, float s)
    {
        foreach (var (x, y, color) in new[] { (-0.32f, -0.22f, new Color(150, 62, 46)), (0.04f, -0.22f, new Color(64, 96, 112)), (-0.14f, -0.02f, new Color(166, 122, 48)) })
        {
            Box(renderer, c, s, x, y, 0.28f, 0.42f, color);
            Box(renderer, c, s, x, y, 0.28f, 0.05f, Dark);
            Box(renderer, c, s, x, y + 0.13f, 0.28f, 0.03f, Dark);
            Box(renderer, c, s, x, y + 0.28f, 0.28f, 0.03f, Dark);
        }
    }

    private static void Antenna(Renderer renderer, Vector2 c, float s)
    {
        var top = c + new Vector2(0f, -0.36f) * s;
        renderer.DrawLine(top, c + new Vector2(-0.2f, 0.44f) * s, 0.035f * s, Dark);
        renderer.DrawLine(top, c + new Vector2(0.2f, 0.44f) * s, 0.035f * s, Dark);
        for (var i = 1; i < 5; i++)
        {
            var y = -0.36f + i * 0.16f;
            var half = i * 0.04f;
            renderer.DrawLine(c + new Vector2(-half, y) * s, c + new Vector2(half + 0.04f, y + 0.16f) * s, 0.025f * s, StoneDark);
            renderer.DrawLine(c + new Vector2(half, y) * s, c + new Vector2(-half - 0.04f, y + 0.16f) * s, 0.025f * s, StoneDark);
        }

        renderer.DrawRing(top, 0.1f * s, 0.02f * s, Color.WhiteSmoke * 0.8f);
        renderer.FillCircle(top, 0.045f * s, new Color(214, 64, 52));
    }

    private static void Truck(Renderer renderer, Vector2 c, float s)
    {
        Box(renderer, c, s, -0.44f, -0.22f, 0.54f, 0.42f, Olive);
        Box(renderer, c, s, -0.32f, -0.22f, 0.03f, 0.42f, Dark * 0.5f);
        Box(renderer, c, s, -0.12f, -0.22f, 0.03f, 0.42f, Dark * 0.5f);
        Box(renderer, c, s, 0.12f, -0.08f, 0.3f, 0.28f, new Color(104, 112, 74));
        Box(renderer, c, s, 0.24f, -0.04f, 0.14f, 0.11f, new Color(170, 200, 210));
        foreach (var x in new[] { -0.28f, 0.26f })
        {
            renderer.FillCircle(c + new Vector2(x, 0.22f) * s, 0.11f * s, Dark);
            renderer.FillCircle(c + new Vector2(x, 0.22f) * s, 0.045f * s, Stone);
        }
    }

    private static void Plane(Renderer renderer, Vector2 c, float s)
    {
        renderer.FillRotatedRect(c + new Vector2(0f, -0.04f) * s, new Vector2(0.92f, 0.16f) * s, 0f, new Color(120, 130, 120));
        renderer.FillRotatedRect(c + new Vector2(0f, 0.3f) * s, new Vector2(0.4f, 0.1f) * s, 0f, new Color(120, 130, 120));
        Box(renderer, c, s, -0.07f, -0.3f, 0.14f, 0.7f, new Color(146, 156, 144));
        renderer.FillCircle(c + new Vector2(0f, -0.31f) * s, 0.07f * s, new Color(146, 156, 144));
        Box(renderer, c, s, -0.045f, -0.26f, 0.09f, 0.09f, new Color(170, 205, 215));
        foreach (var x in new[] { -0.26f, 0.26f })
        {
            renderer.FillCircle(c + new Vector2(x, -0.13f) * s, 0.055f * s, Dark);
        }
    }

    private static void Parachute(Renderer renderer, Vector2 c, float s)
    {
        foreach (var x in new[] { -0.3f, -0.1f, 0.1f, 0.3f })
        {
            renderer.DrawLine(c + new Vector2(x, -0.1f) * s, c + new Vector2(0f, 0.24f) * s, MathF.Max(1f, 0.015f * s), Dark);
        }

        // The top half of a disc, in strips of alternating colors.
        const int strips = 14;
        for (var i = 0; i < strips; i++)
        {
            var x = -1f + (i + 0.5f) * 2f / strips;
            var height = MathF.Sqrt(1f - x * x) * 0.34f;
            Box(renderer, c, s, x * 0.36f - 0.027f, -0.08f - height, 0.054f, height, i / 2 % 2 == 0 ? new Color(232, 226, 208) : new Color(208, 116, 58));
        }

        Box(renderer, c, s, -0.11f, 0.2f, 0.22f, 0.2f, Wood);
        Box(renderer, c, s, -0.11f, 0.28f, 0.22f, 0.03f, Dark);
    }

    private static void FallenPole(Renderer renderer, Vector2 c, float s)
    {
        renderer.DrawLine(c + new Vector2(-0.42f, 0.24f) * s, c + new Vector2(0.38f, -0.16f) * s, 0.07f * s, Wood);
        renderer.DrawLine(c + new Vector2(0.14f, -0.26f) * s, c + new Vector2(0.32f, 0.08f) * s, 0.05f * s, Wood);
        renderer.DrawLine(c + new Vector2(0.14f, -0.26f) * s, c + new Vector2(-0.2f, -0.12f) * s, MathF.Max(1f, 0.015f * s), Dark);
        renderer.DrawLine(c + new Vector2(0.32f, 0.08f) * s, c + new Vector2(0.06f, 0.32f) * s, MathF.Max(1f, 0.015f * s), Dark);
    }

    private static void Campfire(Renderer renderer, Vector2 c, float s)
    {
        renderer.DrawLine(c + new Vector2(-0.2f, 0.2f) * s, c + new Vector2(0.2f, 0.1f) * s, 0.07f * s, Wood);
        renderer.DrawLine(c + new Vector2(-0.2f, 0.1f) * s, c + new Vector2(0.2f, 0.2f) * s, 0.07f * s, Wood);
        Triangle(renderer, c + new Vector2(0f, -0.24f * s), 0.38f * s, 0.14f * s, new Color(232, 110, 40));
        Triangle(renderer, c + new Vector2(0f, -0.08f * s), 0.22f * s, 0.07f * s, Lamp);
    }

    private static void Mountain(Renderer renderer, Vector2 c, float s)
    {
        Triangle(renderer, c + new Vector2(0.2f, -0.18f) * s, 0.56f * s, 0.28f * s, new Color(104, 112, 118));
        Triangle(renderer, c + new Vector2(-0.12f, -0.4f) * s, 0.78f * s, 0.36f * s, new Color(124, 130, 134));
        Triangle(renderer, c + new Vector2(-0.12f, -0.4f) * s, 0.2f * s, 0.092f * s, Color.WhiteSmoke);
    }

    private static void BorderPost(Renderer renderer, Vector2 c, float s)
    {
        Box(renderer, c, s, -0.42f, -0.14f, 0.32f, 0.54f, Wall);
        Box(renderer, c, s, -0.46f, -0.2f, 0.4f, 0.07f, StoneDark);
        Box(renderer, c, s, -0.36f, -0.04f, 0.2f, 0.14f, new Color(92, 122, 140));

        // The barrier is up: the way is about to open.
        for (var i = 0; i < 6; i++)
        {
            var from = new Vector2(0.02f + i * 0.055f, 0.2f - i * 0.095f);
            renderer.DrawLine(c + from * s, c + (from + new Vector2(0.055f, -0.095f)) * s, 0.06f * s, i % 2 == 0 ? new Color(206, 58, 48) : Color.WhiteSmoke);
        }

        Box(renderer, c, s, -0.03f, 0.14f, 0.1f, 0.26f, StoneDark);
    }

    /// <summary>A rectangle given in fractions of the object.</summary>
    private static void Box(Renderer renderer, Vector2 center, float size, float x, float y, float width, float height, Color color) =>
        renderer.FillRect(center.X + x * size, center.Y + y * size, width * size, height * size, color);

    /// <summary>A triangle with a flat base, made of strips two pixels high.</summary>
    private static void Triangle(Renderer renderer, Vector2 apex, float height, float halfWidth, Color color)
    {
        var strips = Math.Max(3, (int)(height / 2f));
        var step = height / strips;
        for (var i = 0; i < strips; i++)
        {
            var half = halfWidth * (i + 0.5f) / strips;
            renderer.FillRect(apex.X - half, apex.Y + i * step, half * 2f, step + 0.5f, color);
        }
    }

    /// <summary>An object with its place on screen.</summary>
    private readonly record struct Placement(Prop Prop, Vector2 Center, float Size);
}
