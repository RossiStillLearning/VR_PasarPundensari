using UnityEngine;
using UnityEngine.UI;

public class BeliMakanan : MonoBehaviour
{
    public GameObject popupGagal; 
    public GameObject objekMakanan3D; 
    public GameObject menuYangHarusDitutup; 

    [Header("Efek Layar (HUD)")]
    public GameObject popupMakananHUD;  // Objek Image di layar kamera
    public Image ikonMakananHUD;        // Komponen Image untuk mengganti gambarnya
    public Sprite gambarMakananIni;     // Gambar makanan (Sprite) spesifik tombol ini

   public void LakukanTransaksi()
{
    if (ManajerKoin.totalKoin > 0)
    {
        // 1. Kurangi koin & hilangkan makanan di meja
        ManajerKoin.totalKoin -= 1;
        if (objekMakanan3D != null) objekMakanan3D.SetActive(false); 
        if (menuYangHarusDitutup != null) menuYangHarusDitutup.SetActive(false);
        
        // ---- TAMBAHKAN 1 BARIS INI ----
        // Kirim gambar makanan ini ke tas inventory
        ManajerInventory.instance.TambahItem(gambarMakananIni, objekMakanan3D);
        // -------------------------------

        // 2. Munculkan popup HUD (Biarkan kode lama Anda tetap di sini)
        if (popupMakananHUD != null && ikonMakananHUD != null)
        {
            ikonMakananHUD.sprite = gambarMakananIni; 
            popupMakananHUD.SetActive(true); 
            Invoke("TutupPopupHUD", 3f); 
        }
        
        Debug.Log("Pembelian Sukses!");
    }
    else
    {
        if (popupGagal != null) popupGagal.SetActive(true);
    }
}

    // Fungsi tambahan untuk mematikan gambar setelah beberapa detik
    void TutupPopupHUD()
    {
        if (popupMakananHUD != null)
        {
            popupMakananHUD.SetActive(false);
        }
    }
}