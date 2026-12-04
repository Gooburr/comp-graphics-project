# comp graphics project
# Project Overview

This is a simple game where you run from seagulls andtry to pick up coconuts. If you get 10 coconuts, you win. If a seagull hits you, you lose.

Controls:
- WASD movement
- 1 toggle diffuse (player)
- 2 toggle specular (player) 
- 3 toggle ambient (player)
- 4 toggle rim light (player)
- 5 toggle toon shader (player)
- 6 Toggle Island Texture

*Note all shaders toggled by number keys are on my default 

# Burr Anderson

water shader
![water shader graph](image-4.png)
- uses a cubemap with a 3d texture of the sky
- sine waves and noise as a vertex shader impacting the Z-axis to appear as moving water
- two different colours (cyan and blue) lerped along sine/noise to give water more texture
NEW:
- reflection probe to give reflection off of surface of water
- scrolling caustics texture

fire shader
![fire shader graph](image-5.png)
- uses a sine wave to "wiggle" the fire, alongside emissions and alpha to make it emit light and translucent. 
- The colors also use a sine wave to vary along the height of the fire.

damage vignette shader
![vignette in color grading shader graph](image-6.png)
- adds a red vignette based on the distance from the center of the screen
- only appears when player is damaged due to lerp with "Vignette" float



# Jacob Coleman

Shader #1 - Multitexture shader (used for island)

<img width="937" height="825" alt="image" src="https://github.com/user-attachments/assets/e0f7c28f-5c4e-47bf-b290-a3a3919b1439" />

This shader takes in RGBA inputs from a map in order to add certain texture is specific spots. It's benefitial because it's let's us have more texture while using less draw calls. Additional it lets us pain on details to add variety to a surface. This is also the shader for the shader based texturing mark.

<img width="1072" height="732" alt="image" src="https://github.com/user-attachments/assets/9a1006e2-c89f-433a-9108-50221c6dc518" />

The top section samples the splat map in order to seperate the RGBA and then add the texture to the each channel. Using lerp in order to combine it back for soft edges and gradients. I then multiply everything back together and then it's passed through a quick branch node to make it togglable for the submission.

<img width="1477" height="791" alt="image" src="https://github.com/user-attachments/assets/a0ba2eb8-844c-417b-963c-896ff74ced1d" />

The bottom section is more of the same but this time insted it's the normal map. I also made the call down here to recombine with addition instead of multiplication. This felt like it made more sense for the normal map as it close simulated height overlapping I think.

Shader #2 - Trail (used on seagulls)

<img width="1405" height="916" alt="image" src="https://github.com/user-attachments/assets/0b9e668d-f77d-4c1b-bc49-b987b87d117c" />

Full discosure: This was copied from a tutorial https://youtu.be/wvK6MNlmCCE?si=ufiNuMlmTmSkpGkd 

I copied it from a tutorial because I didn't really know where to start with a trail effect and once I started watching the video I thought the methods he was using were very interesting and I wanted to try implementing them myself.

So starting out the shader graph itself is built to create a dissolve effect by having scrolling noise and then also adding a gradient white wall by taking the red value out of the default UVs. This makes it so that the gradient is more visible the further to the right you are, creating a dissolving effect. Then at the bottom you have a scroling texture that tiles horizontally to give the trail a shape. I make mine two streaks with a gap in between in order to make the efffect come off the edges of the seagull's wings. 

Then I also use a simular method to how we made the dissolve effect by using the UVs in order to create gradient color that I ultimately didn't utalize in the effect in game.

<img width="945" height="457" alt="image" src="https://github.com/user-attachments/assets/3786f0fa-cd90-4fe7-9f55-b868187528dc" />

I also remade the vertex shader that I used for the seagull wings in order to have the trail move up and down with the wings.

<img width="437" height="672" alt="image" src="https://github.com/user-attachments/assets/c48d9783-1722-455d-b879-dc772afd2a2f" />

Finally, the last things that ties it all together is using a trail renderer so Unity could hande making the trail track to the seagulls.


Shader #3 - Footprints

<img width="1452" height="680" alt="image" src="https://github.com/user-attachments/assets/654502e0-43c2-48a6-8890-b4584ae1aec5" />

This was probably my simplest visual effect. I just made a shader graph that take in a normal map and a texture and there is also a boolean that flips the UVs so that it's possible to alternate left and right steps without needing extra textures. This effect works by spawing a decal after the player has moved for 30 frames and it will alternate left and right. The decal will also fade over time until it disappers.





Zehra Suleman

Initial Preposal:
https://docs.google.com/document/d/1WpICWOhZylKiqK6zDBZAsAWr7lVRbFpCSJHpwwjpjZU/edit?tab=t.0

project progression video
https://youtu.be/bhNrprUjXzY

final video presentation
https://youtu.be/o0Vi4dSJJKE 
