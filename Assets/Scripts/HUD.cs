using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Interfaz : MonoBehaviour
{
    public GameObject panelInterfaz;

    public GameObject panelVictoria;
    public GameObject panelDerrota;
    public TextMeshProUGUI textoFrutas;
    public Button botonReiniciarVictoria;
    public Button botonReiniciarDerrota;
    int numFrutas = 0;

    // Start is called before the first frame update
    void Start()
    {
        botonReiniciarVictoria.onClick.AddListener(Reiniciar);
        botonReiniciarDerrota.onClick.AddListener(Reiniciar);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ObtenerFruta(int cuantas)
    {
        numFrutas += cuantas;
        UpdateText();
    }

    void UpdateText()
    {
        textoFrutas.text = "Frutas: " + numFrutas;
    }

    public void Victoria()
    {
        panelVictoria.SetActive(true);
        panelVictoria.SetActive(true);
        Time.timeScale = 0f;
    }
    
    public void Derrota()
    {
        panelDerrota.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Reiniciar()
    {
        panelDerrota.SetActive(false);
        panelDerrota.SetActive(false);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}