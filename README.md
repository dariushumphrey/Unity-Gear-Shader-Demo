# Unity Gear Shader Demo
https://github.com/user-attachments/assets/b3763443-2ed9-4b3b-a884-7916ba2e0132

# Explanation - Gear Shader

The Gear Shader masks and textures zones of an asset corresponding to grayscale color channels of that asset's Base Color map:

* R - Shades regions in the Red channel. 
* G - Shades regions in the Green channel.
* B - Shades regions in the Blue channel. 
* A - Shades regions in the Alpha (Opacity) channel.

Initially, two colors (A, B) are connected to a Lerp node, with a color channel connected as T to mask the color zone. The output of that Lerp node is connected to another Lerp node as A, while another color is plugged as B and another color channel is plugged as T to mask that color zone. The process repeats until all channels are used, with the final Lerp output connected to the Fragment Shader's Base Color channel.

* The process is identical for Roughness (plugged into Smoothness input) and Metallic, except a float is used as B for the Lerp chain. 

Baked maps like Ambient Occlusion, Curvature, and Height are exported in an asset's Mesh Map, and are connected to the Base Color's last Lerp output before its connection to the Fragment Shader:

* Ambient Occlusion is added by connecting the Lerp output and the AO map to a Multiply node. The Ambient Occlusion strength can be tuned by connecting the map to a Power node before the Multiply node.
* Curvature is added by connecting the map to a Smoothstep node to brighten the edges. The output is used as T for a Lerp node with the Base Color Lerp output (A) and a color (B) to shade the edges.
	* Regions where edge detail should not appear are connected to a One Minus node, and are multiplied with the output of the Smoothstep node.
	* Edge wear decay is introduced by multiplying the Smoothstep output with a Simple Noise node. The decay strength can be tuned by connecting the Noise node to a Power node before the Multiply node. 
* Height is added by connecting the map to a Smoothstep node and using the output as T for a Lerp node with the Base Color Lerp output and a color. Height is used for color variation in this shader. 
	*  The strength can be tuned by multiplying the Smoothstep output with a float before its Lerp node connection.

The Normal and Emission maps are connected normally. Though there is no Lerp chain for the Emissive map, it shares a similar initial configuration to the Base Color Lerp chain. Emissive strength can be tuned through a float.

Exposed variables:
* Zone 1-4 Color, Roughness, Metallic
* Ambient Occlusion Strength 
* Edge Wear Color, Strength
* Color Variation Color, Strength
* Emission Color, Strength

<img width="5107" height="2380" alt="M_Voc_Shader" src="https://github.com/user-attachments/assets/c4d7bef4-5ae5-4911-b95c-d729360b4b23" />

```csharp
//From ShaderSwatchScript.cs

void Start()
{
    previewColorOne.color = shader.GetColor("Zone_01_Color");
    previewColorTwo.color = shader.GetColor("Zone_02_Color");
    previewColorThree.color = shader.GetColor("Zone_03_Color");
    previewColorFour.color = shader.GetColor("Zone_04_Color");
    previewEmissiveColor.color = shader.GetColor("Emission_Color");
}

public void SendShader()
{
    if(shader != manager.appliedShader || !manager.appliedShader)
    {
        manager.appliedShader = shader;
        manager.ApplyShader();
    }

    else
    {
        Debug.Log("Gear already has this shader applied!");
    }
}
```

```csharp
//From ShaderManagerScript.cs

public void ApplyShader()
{
    asset.GetComponent<MeshRenderer>().material = appliedShader;
    activeShaderNoticeText.text = "Current Shader: " + appliedShader.name;
}
```

## Auxiliary Systems
* Shader Swatch - The color palette of each shader is displayed in a five-quadrant swatch:
	* Zone 1 - Bottom 
	* Zone 2 - Left 
	* Zone 3 - Top 
	* Zone 4 - Right 
	* Emissive - Center

The color for each swatch quadrant is retrieved by getting the reference name for the zone color (Zone_0#_Color, Emission_Color).

* Inspect Page - The Inspect Page, styled after Destiny 2's inspect page, features a soft vertical camera bob and a turntable to rotate an asset on the Y-axis while clicking and dragging. Unique to the Vision of Confluence for the demo, selecting certain shaders changes its weapon icon to match its drop source or rarity.

<table>
	<tr>
	<td align="center"><img width="1920" height="1080" alt="image_006_0001" src="https://github.com/user-attachments/assets/66b19cae-ed87-495d-a676-9b0d915e3a98" width="600"/></td>
	</tr>
</table>

<table>
	<tr>
	<td align="center"><img width="1920" height="2160" alt="image (13)" src="https://github.com/user-attachments/assets/f72c855f-31fe-4ae9-8bbb-17d9c799e8fc" width="280"/></td>
	<td align="center"><img width="1920" height="2160" alt="image (15)" src="https://github.com/user-attachments/assets/d0e41ea5-8cad-4dcd-a22e-1907b2ec8a3f" width="280"/></td>
	</tr>
	<tr>
	<td align="center"><img width="3840" height="3240" alt="image (18)" src="https://github.com/user-attachments/assets/5d8aaa8a-06d5-4a8f-aae2-f0a598187232" width="280"/></td>
	<td align="center"><img width="3840" height="3240" alt="image (19)" src="https://github.com/user-attachments/assets/24996e34-97df-4059-ad95-33bb102d693f" width="280"/></td>
	</tr>
</table>

# Explanation - Scope Indicator

For the scope to indicate a weapon is low on ammunition, 50% of a weapon's full magazine size is saved as a value, rounded up to the nearest number. Every time a weapon fires, a check occurs to see if the current magazine is halfway depleted. If so, the scope material is swapped for another material. When the magazine capacity is fully restored, its default material is applied.

```csharp
//From AmmoIndicatorScript.cs

void Start()
{
    StartCoroutine(InitializeDelay());
}

void Update()
{
    if(!lockout)
    {
        if (weapon.firing)
        {
            if (weapon.currentAmmo < halfPercent)
            {
                indicator.GetComponent<MeshRenderer>().material = lowAmmo;
                lockout = true;
            }
        }
    }
        
    else
    {
        if(weapon.currentAmmo >= weapon.ammoSize)
        {
            indicator.GetComponent<MeshRenderer>().material = defaultAmmo;
            lockout = false;
        }
    }
}

IEnumerator InitializeDelay()
{
    yield return null;
    fullAmmoReference = weapon.ammoSize;

    halfPercent /= 100;
    halfPercent *= fullAmmoReference;
    halfPercent = Mathf.Round(halfPercent);
}
```
