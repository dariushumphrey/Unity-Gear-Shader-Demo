using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShaderManagerScript : MonoBehaviour
{
    public DemoManagerScript demo;
    public GameObject asset;
    public Transform turntable;
    public Material appliedShader;
    public TextMeshProUGUI activeShaderNoticeText;
    public TextMeshProUGUI flavorTextNotice;
    public TextMeshProUGUI weaponNameNotice;
    public Image gearIcon;
    public Image rarityBorder;
    public Sprite legendaryIcon, adeptIcon, timelostIcon, dTwoIcon;
    public Color legendaryColor, exoticColor;
    public float rotateRate = 2.0f;

    private float yaw = 0.0f;
    private bool autoTurn = false;
    private float dragCheck = 0.2f;
    private float dragDelayTimer = 0.0f;
    private bool switchSignal = false;
    // Start is called before the first frame update
    void Start()
    {
        activeShaderNoticeText.text = "Current Shader: Legendary";
    }

    // Update is called once per frame
    void Update()
    {
        if(!switchSignal)
        {
            if (Input.GetMouseButton(0))
            {
                dragDelayTimer += Time.deltaTime;
                if (dragDelayTimer >= dragCheck)
                {
                    dragDelayTimer = dragCheck;
                    yaw += rotateRate * Input.GetAxis("Mouse X");
                    turntable.localRotation = Quaternion.Lerp(turntable.localRotation, Quaternion.Euler(turntable.localRotation.x, yaw, turntable.localRotation.z), rotateRate * Time.deltaTime);
                }
            }

            else if (Input.GetMouseButtonUp(0))
            {
                autoTurn = true;
                dragDelayTimer = 0.0f;
            }

            if (autoTurn)
            {
                turntable.localRotation = Quaternion.Lerp(turntable.localRotation, Quaternion.Euler(turntable.localRotation.x, yaw, turntable.localRotation.z), rotateRate * Time.deltaTime);
                if (Quaternion.Angle(turntable.localRotation, Quaternion.Euler(turntable.localRotation.x, yaw, turntable.localRotation.z)) < 0.1f)
                {
                    turntable.localRotation = Quaternion.Euler(turntable.localRotation.x, yaw, turntable.localRotation.z);
                    autoTurn = false;
                }
            }
        }

        else
        {
            turntable.localRotation = Quaternion.Lerp(turntable.localRotation, Quaternion.identity, (rotateRate * 2) * Time.deltaTime);
            if (Quaternion.Angle(turntable.localRotation, Quaternion.identity) < 0.1f)
            {
                turntable.localRotation = Quaternion.identity;
                demo.SwitchDemos();
            }
        }
        
        if(Input.GetKeyDown(KeyCode.E))
        {
            if(!switchSignal)
            {
                switchSignal = true;
            }
        }
    }

    public void ApplyShader()
    {
        asset.GetComponent<MeshRenderer>().material = appliedShader;
        activeShaderNoticeText.text = "Current Shader: " + appliedShader.name;
        if (appliedShader.name == "Adept")
        {
            weaponNameNotice.text = "VISION OF CONFLUENCE (ADEPT)";
            flavorTextNotice.text = "In the abyss of time, all the lines converge...upon you.";
            rarityBorder.color = exoticColor;
            gearIcon.sprite = adeptIcon;
        }     

        else
        {
            if (appliedShader.name == "Timelost")
            {
                weaponNameNotice.text = "VISION OF CONFLUENCE (TIMELOST)";
                flavorTextNotice.text = "In the abyss of time, all the lines converge...upon you.";
                rarityBorder.color = legendaryColor;
                gearIcon.sprite = timelostIcon;
            }

            else
            {
                if (weaponNameNotice.text != "VISION OF CONFLUENCE")
                {
                    weaponNameNotice.text = "VISION OF CONFLUENCE";
                    flavorTextNotice.text = "What you have seen will mark you forever.";
                    rarityBorder.color = legendaryColor;
                }

                if (appliedShader.name == "Destiny 2")
                {
                    gearIcon.sprite = dTwoIcon;
                }

                else
                {
                    gearIcon.sprite = legendaryIcon;
                }
            }
        }
    }

    private void OnDisable()
    {
        switchSignal = false;
        autoTurn = false;
        yaw = 0.0f;
    }
}
