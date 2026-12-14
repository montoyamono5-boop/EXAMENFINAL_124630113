package com.example.examen2_124630113.data.repository

import com.example.examen2_124630113.data.model.ActualizarIncidenciaRequest
import com.example.examen2_124630113.data.model.CambiarEstadoRequest
import com.example.examen2_124630113.data.model.CrearIncidenciaRequest
import com.example.examen2_124630113.data.model.Incidencia
import com.example.examen2_124630113.data.model.Resource
import com.example.examen2_124630113.data.network.ApiService
import com.example.examen2_124630113.data.network.ErrorParser
import kotlinx.coroutines.CancellationException
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext
import retrofit2.Response

class IncidenciaRepository(private val apiService: ApiService) {

    suspend fun getIncidencias(): Resource<List<Incidencia>> =
        ejecutar("cargar las incidencias") { apiService.getIncidencias() }

    suspend fun createIncidencia(titulo: String, descripcion: String): Resource<Incidencia> =
        ejecutar("crear la incidencia") { apiService.createIncidencia(CrearIncidenciaRequest(titulo, descripcion)) }

    suspend fun updateIncidencia(id: Int, titulo: String, descripcion: String, estado: String): Resource<Incidencia> =
        ejecutar("actualizar la incidencia") {
            apiService.updateIncidencia(id, ActualizarIncidenciaRequest(titulo, descripcion, estado))
        }

    suspend fun cambiarEstado(id: Int, estado: String): Resource<Incidencia> =
        ejecutar("cambiar el estado") { apiService.cambiarEstado(id, CambiarEstadoRequest(estado)) }

    suspend fun deleteIncidencia(id: Int): Resource<Unit> =
        ejecutar("eliminar la incidencia") { apiService.deleteIncidencia(id) }

    /** Ejecuta la llamada y traduce 400/401/404/5xx y errores de red a mensajes claros. */
    @Suppress("UNCHECKED_CAST")
    private suspend fun <T> ejecutar(accion: String, llamada: suspend () -> Response<T>): Resource<T> =
        withContext(Dispatchers.IO) {
            try {
                val response = llamada()
                when {
                    response.isSuccessful -> Resource.Success(response.body() ?: (Unit as T)) // 204 llega sin cuerpo
                    response.code() == 401 -> {
                        val expirado = response.headers()["X-Token-Expired"] == "true"
                        Resource.Error(
                            if (expirado) "Tu sesión ha expirado. Inicia sesión de nuevo."
                            else "Sesión inválida. Inicia sesión de nuevo.",
                            isUnauthorized = true
                        )
                    }
                    else -> Resource.Error(ErrorParser.mensajeHttp(response, accion))
                }
            } catch (e: CancellationException) {
                throw e
            } catch (e: Exception) {
                Resource.Error(ErrorParser.mensajeConexion(e))
            }
        }
}
