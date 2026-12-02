using Raylib_cs;

Raylib.InitWindow(1280, 720, "HotelGame Prototype");
Raylib.SetTargetFPS(60);

while (!Raylib.WindowShouldClose())
{
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.RayWhite);
    Raylib.DrawText("HotelGame Prototype", 20, 20, 20, Color.DarkGray);
    Raylib.EndDrawing();
}

Raylib.CloseWindow();
