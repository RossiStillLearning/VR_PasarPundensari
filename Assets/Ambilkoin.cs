using UnityEngine;

public class AmbilKoin : MonoBehaviour
{
    public GameObject popupBerhasil; // Masukkan PopupKoin ke sini nanti

    // Fungsi ini dipanggil saat button "Ambil Koin" diklik
    public void SimpanKoinKeDompet()
    {
        // 1. Tambah jumlah koin di Global State
        ManajerKoin.totalKoin += 1; 

        // 2. Munculkan notifikasi "Koin Berhasil Disimpan"
        if (popupBerhasil != null)
        {
            popupBerhasil.SetActive(true);
        }

        // 3. Tampilkan di Console untuk testing
        Debug.Log("Koin berhasil disimpan! Total Koin Anda: " + ManajerKoin.totalKoin);

        // 4. (Opsional) Hancurkan koin 3D di meja agar tidak bisa diambil berkali-kali
        // Destroy(gameObject); 
    }
}