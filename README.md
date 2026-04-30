# CubeRunner AI: Autonomous Speedrun Agent 🏃‍♂️🟦

![Geometry Dash AI Demo](https://img.shields.io/badge/AI-Deep%20Reinforcement%20Learning-blue) ![Unity](https://img.shields.io/badge/Engine-Unity%20(C%23)-black) ![Algorithm](https://img.shields.io/badge/Algorithm-PPO-success)

A complete reconstruction of the classic Geometry Dash physics in Unity, featuring an autonomous Deep Reinforcement Learning agent capable of achieving perfect runs.

## 🧠 Artificial Intelligence Architecture

This project leverages the **Unity ML-Agents Toolkit** to train a neural network capable of predicting the exact jump timings required to survive the obstacle course.

### Training Algorithm: Proximal Policy Optimization (PPO)
The agent was trained using **PPO**, a state-of-the-art policy gradient method that strikes a balance between ease of tuning, sample complexity, and performance.

#### Hyperparameters & Configuration
* **Network Size**: 2 Hidden Layers, 256 Units each (Feature Normalization enabled)
* **Training Scale**: 5,000,000 Maximum Steps
* **Batch Size**: 1024
* **Experience Buffer**: 10240
* **Learning Rate**: `3.0e-4` (Linear Decay Schedule)
* **Time Horizon**: 64 steps

## 🎮 Environment & Physics

The Unity environment was built from scratch to perfectly emulate the tight, unforgiving 2D physics of Geometry Dash. 
* Constant forward velocity.
* Strict gravity and jump impulse forces.
* Instant-death collision detection.

## 🎯 Reward Shaping (The Core of the Agent)

To train an agent that actually completes the level instead of finding loopholes, the reward function was carefully engineered:
* **Extrinsic Reward**: The agent is rewarded for staying alive and moving forward.
* **Negative Reward (Penalty)**: The agent receives a harsh penalty upon colliding with a spike or a wall.
* **Transfer Learning & Controlled Chaos**: The environment introduces subtle randomness during training to prevent the neural network from simply memorizing the level layout (overfitting), forcing it to learn a generalized visual/spatial policy.

## 🚀 Results

After **10 Million total training steps** across massively parallel instances of the environment (accelerated via Time Scale = 5x), the agent successfully escaped local minima and achieved a **100% success rate** on the trained course.

## ⚙️ Requirements
* Unity Editor (2022.3 LTS or newer recommended)
* Unity ML-Agents Package
* Python 3.9+ (for the mlagents-learn trainer)
* PyTorch

---
*Created as an engineering and AI research project. Not affiliated with RobTop Games.*
