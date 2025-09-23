🐑 Counting Sheep
A simple Unity game created to demonstrate the four pillars of Object-Oriented Programming:
- Encapsulation
- Abstraction
- Inheritance
- Polymorphism

The goal is simple:
- Click on the sheep 🐑 to score points.
- Avoid the wolves 🐺 — each wolf costs you a life.
When the game ends, your name and score are saved and displayed on the menu scene (data persistence).

🎮 Features
- Three scenes: Menu, Main Game, and Credits.
- Data persistence across sessions (player name + last score).
- UI elements: Sheep count, Wolf count, Lives remaining, Game Over screen.
- Randomized spawning to keep gameplay fresh.
- Particle effects when sheep/wolves are clicked.

🖥️ Development Details
- Unity Editor version: 6000.2.0f1
- Input Manager: Both Old and New Input system enabled
- Language: C# (MonoBehaviour scripts)

📚 OOP Demonstrations
- Encapsulation: Private fields with public getters/setters (MainManager, DataManager).
- Abstraction: High-level methods like GameOver(), Launch(), and SetNewLastScore() hide internal complexity.
- Inheritance: Sheep and Wolf both inherit from the base class Target.
- Polymorphism: Overridden OnHit() methods in Sheep and Wolf provide different behaviors, plus overloaded methods for combo multipliers.

📝 Lesson Learned
✨ Always clean up the code and don’t repeat a function in multiple methods.
Duplicating logic (like saving data in multiple places) can cause persistent bugs — centralizing responsibilities is key!

🙏 Acknowledgments

This game includes free 3D assets, generously provided by the following creators:
1. “Sleepy Sheepy” by Tomato Owl;
Available at: Sketchfab;
Licensed under: Creative Commons Attribution (CC BY 4.0).
3. “Brown wolf ears” by Reh;
Available at: Sketchfab;
Licensed under: Creative Commons Attribution (CC BY 4.0).
4. "aphmau_wolf_ears_and_tail tgetgheh" by GochaZaba11;
Available at: Sketchfab;
Licensed under: Creative Commons Attribution (CC BY 4.0).

A big thank-you to these creators for sharing their amazing work!

📷 Screenshots / Demo Video
[▶️ Watch the demo on Google Drive](https://drive.google.com/file/d/1f2klqrYw3ppBDh1DDQSUtiGwVFkOGd0D/view?usp=sharing)  
![Gameplay Screenshot](https://drive.google.com/uc?export=view&id=1uNhrf9nvflfTYaCxD0i01IAyz7UABZKk)
