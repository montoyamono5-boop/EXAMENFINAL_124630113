package com.example.examen2_124630113.data.network

import com.example.examen2_124630113.BuildConfig
import org.json.JSONObject
import retrofit2.Response
import java.io.IOException
import java.net.ConnectException
import java.net.SocketTimeoutException
import java.net.UnknownHostException

/** Traduce errores HTTP y de red a mensajes claros para el usuario. */
object ErrorParser {

    /** Lee el campo "mensaje" del JSON de error que devuelve la API. */
    fun mensajeDelServidor(response: Response<*>): String? = try {
        val cuerpo = response.errorBody()?.string()
        if (cuerpo.isNullOrBlank()) null
        else JSONObject(cuerpo).optString("mensaje").takeIf { it.isNotBlank() }
    } catch (e: Exception) {
        null
    }

    fun mensajeHttp(response: Response<*>, accion: String): String {
        val delServidor = mensajeDelServidor(response)
        return when (response.code()) {
            400 -> delServidor ?: "Datos no válidos: revisa el título y la descripción."
            404 -> delServidor ?: "La incidencia ya no existe."
            in 500..599 -> "Error del servidor (${response.code()}) al $accion."
            else -> delServidor ?: "Error al $accion (${response.code()})."
        }
    }

    fun mensajeConexion(e: Exception): String = when (e) {
        is ConnectException, is UnknownHostException ->
            "No se pudo conectar con la API (${BuildConfig.API_BASE_URL}). Verifica que esté en ejecución y que la URL sea correcta."
        is SocketTimeoutException ->
            "La API tardó demasiado en responder. Inténtalo de nuevo."
        is IOException ->
            "Error de conexión: ${e.localizedMessage ?: "sin respuesta del servidor"}"
        else ->
            "Error inesperado: ${e.localizedMessage ?: e.javaClass.simpleName}"
    }
}
