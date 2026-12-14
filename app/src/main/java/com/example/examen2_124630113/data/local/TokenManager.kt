package com.example.examen2_124630113.data.local

import android.content.Context
import android.content.SharedPreferences
import android.util.Base64
import androidx.security.crypto.EncryptedSharedPreferences
import androidx.security.crypto.MasterKey
import org.json.JSONObject

class TokenManager(context: Context) {

    private val prefs: SharedPreferences = try {
        val masterKey = MasterKey.Builder(context)
            .setKeyScheme(MasterKey.KeyScheme.AES256_GCM)
            .build()

        EncryptedSharedPreferences.create(
            context,
            "secure_token_prefs",
            masterKey,
            EncryptedSharedPreferences.PrefKeyEncryptionScheme.AES256_SIV,
            EncryptedSharedPreferences.PrefValueEncryptionScheme.AES256_GCM
        )
    } catch (e: Exception) {
        context.getSharedPreferences("token_prefs_fallback", Context.MODE_PRIVATE)
    }

    fun saveToken(token: String) {
        prefs.edit().putString(KEY_TOKEN, token).apply()
    }

    fun getToken(): String? {
        return prefs.getString(KEY_TOKEN, null)
    }

    fun clearToken() {
        prefs.edit().remove(KEY_TOKEN).apply()
    }

    /** Hay sesión solo si existe token y aún no llegó su hora de expiración (claim "exp" del JWT). */
    fun isLoggedIn(): Boolean {
        val token = getToken()
        if (token.isNullOrBlank()) return false
        return System.currentTimeMillis() < expiracionMillis(token)
    }

    /** true si había token pero ya expiró (para avisar al usuario en el login). */
    fun tokenExpirado(): Boolean {
        val token = getToken()
        return !token.isNullOrBlank() && System.currentTimeMillis() >= expiracionMillis(token)
    }

    private fun expiracionMillis(jwt: String): Long = try {
        val payload = jwt.split(".")[1]
        val json = String(Base64.decode(payload, Base64.URL_SAFE or Base64.NO_PADDING or Base64.NO_WRAP))
        JSONObject(json).getLong("exp") * 1000L
    } catch (e: Exception) {
        0L
    }

    companion object {
        private const val KEY_TOKEN = "jwt_auth_token"
    }
}
