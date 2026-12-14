package com.example.examen2_124630113.data.network

import com.example.examen2_124630113.data.local.TokenManager
import okhttp3.Interceptor
import okhttp3.Response

/**
 * Añade "Authorization: Bearer <token>" a cada petición protegida.
 * Si la API responde 401 en un endpoint protegido, borra el token y avisa a la UI
 * (sesión expirada o inválida). El 401 del login (credenciales incorrectas) NO cierra sesión.
 */
class AuthInterceptor(private val tokenManager: TokenManager) : Interceptor {
    override fun intercept(chain: Interceptor.Chain): Response {
        val originalRequest = chain.request()
        val esLogin = originalRequest.url.encodedPath.endsWith("/auth/login")
        val token = tokenManager.getToken()

        val requestBuilder = originalRequest.newBuilder()
        if (!esLogin && !token.isNullOrBlank()) {
            requestBuilder.header("Authorization", "Bearer $token")
        }

        val response = chain.proceed(requestBuilder.build())

        if (response.code == 401 && !esLogin) {
            tokenManager.clearToken()
            val expirado = response.header("X-Token-Expired") == "true"
            SessionManager.notifyUnauthorized(
                if (expirado) "Tu sesión ha expirado. Inicia sesión de nuevo."
                else "Sesión inválida. Inicia sesión de nuevo."
            )
        }

        return response
    }
}
