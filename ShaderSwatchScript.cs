using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class ShaderSwatchScript : MonoBehaviour
{
    public ShaderManagerScript manager;
    public Material shader;
    public Image previewColorOne, previewColorTwo, previewColorThree, previewColorFour, previewEmissiveColor;
    // Start is called before the first frame update
    void Start()
    {
        previewColorOne.color = shader.GetColor("Zone_01_Color");
        previewColorTwo.color = shader.GetColor("Zone_02_Color");
        previewColorThree.color = shader.GetColor("Zone_03_Color");
        previewColorFour.color = shader.GetColor("Zone_04_Color");
        previewEmissiveColor.color = shader.GetColor("Emission_Color");
    }

    // Update is called once per frame
    void Update()
    {
        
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
}
