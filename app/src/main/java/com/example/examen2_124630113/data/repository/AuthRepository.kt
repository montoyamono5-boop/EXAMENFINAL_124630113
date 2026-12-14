package com.example.examen2_124630113.data.repository

import com.example.examen2_124630113.data.local.TokenManager
import com.example.examen2_124630113.data.model.LoginRequest
import com.example.examen2_124630113.data.model.LoginResponse
import com.example.examen2_124630113.data.model.Resource
import com.example.examen2_124630113.data.network.ApiService
import com.example.examen2_124630113.data.network.ErrorParser
import com.example.examen2_124630113.data.network.SessionManager
import kotlinx.coroutines.CancellationException
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext

class AuthRepository(
    private val apiService: ApiService,
    private val tokenManager: TokenManager
) {
    suspend fun login(usuario: String, password: String): Resource<LoginResponse> {
        return withContext(Dispatchers.IO) {
            try {
                val response = apiService.login(LoginRequest(usuario, password))
                val body = response.body()
                when {
                    response.isSuccessful && body != null -> {
                        tokenManager.saveToken(body.token)
                        SessionManager.resetUnauthorizedEvent()
                        Resource.Success(body)
                    }
                    response.code() == 401 ->
                        Resource.Error("Usuario o contraseña incorrectos.")
                    response.code() == 400 ->
                        Resource.Error(ErrorParser.mensajeDelServidor(response) ?: "Ingrese usuario y contraseña.")
                    else ->
                        Resource.Error("Error en autenticación (${response.code()}).")
                }
            } catch (e: CancellationException) {
                throw e
            } catch (e: Exception) {
                Resource.Error(ErrorParser.mensajeConexion(e))
            }
        }
    }

    fun logout() {
        tokenManager.clearToken()
    }

    fun isLoggedIn(): Boolean {
        return tokenManager.isLoggedIn()
    }
}
