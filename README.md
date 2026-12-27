# Following a moving target in 2D

**Unity · C#** &nbsp; / &nbsp; Game Technology coursework · [Muhammad Afriza Jein](https://github.com/jajajagung)

An enemy follows the player around obstacles on a 2D navigation surface. The project uses NavMeshPlus for the 2D setup and Unity’s NavMeshAgent for path calculation.

## What the controller does

[enemychasing.cs](Assets/enemychasing.cs) connects the moving target to the agent.

1. Cache the attached NavMeshAgent when the scene starts.
2. Disable automatic rotation and up-axis adjustment to preserve the sprite orientation.
3. Pass the target’s current position to SetDestination on each update.

## Try it in Play Mode

Check that the enemy is on a baked navigation surface and has a target assigned. Place a wall between the enemy and the target, leaving a route around it. Move the target to the other side and observe the route change.

## Trade-off

Updating the destination every frame keeps the example simple. For a larger group of enemies, I would profile the cost of those requests and compare it with updating only after the target moves a minimum distance.

For movement along a fixed route, see [Two-point patrol](https://github.com/jajajagung/sistem-waypoint).

---

<details>
<summary>Catatan praktikum asli · Bahasa Indonesia</summary>

# Pathfinding 2D Unity

## 👤 Identitas
- Nama: Muhammad Afriza Jein
- Kelas: GJ24A

## 📚 Nama Tugas
Tugas AI Pathfinding 2D menggunakan Unity dan NavMeshPlus

## 🎮 Deskripsi
Project ini merupakan implementasi pathfinding 2D di Unity, dimana enemy dapat mengejar player menggunakan sistem NavMesh.

## ⚙️ Fitur
- Enemy chasing player
- Pathfinding otomatis
- Menghindari obstacle
- Menggunakan NavMeshPlus (2D)

## 🛠️ Tools
- Unity 6
- NavMeshPlus
- Visual Studio Code

## ▶️ Cara Menjalankan
1. Buka project di Unity Hub
2. Load scene
3. Klik Play
4. Enemy akan mengejar player

</details>
