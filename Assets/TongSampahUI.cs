using UnityEngine;

public class TongSampahUI : MonoBehaviour
{
    [Header("Pengaturan Hadiah")]
    public int koinHadiah = 5; // Jumlah koin yang diberikan

    // Fungsi ini akan dipanggil saat tombol Canvas diklik
    public void KlikTombolBuang()
    {
        // 1. Sistem mencari apakah ada benda ber-Tag "Sampah" di dunia
        GameObject sampahDiTangan = GameObject.FindGameObjectWithTag("Sampah");

        // 2. Jika sampahnya ADA
        if (sampahDiTangan != null)
        {
            // Hilangkan sampahnya
            Destroy(sampahDiTangan);

            // --- BAGIAN TAMBAH KOIN ---
            // Tulis kode untuk memanggil script Koin Anda di sini.
            // Contoh (sesuaikan dengan nama script GameManager Anda):
            // GameManager.instance.TambahKoin(koinHadiah);

            Debug.Log("Sukses! Sampah dibuang, dapat " + koinHadiah + " koin.");
        }
        // Jika tidak ada sampah
        else
        {
            Debug.Log("Tidak ada sampah yang bisa dibuang!");
        }
    }
}