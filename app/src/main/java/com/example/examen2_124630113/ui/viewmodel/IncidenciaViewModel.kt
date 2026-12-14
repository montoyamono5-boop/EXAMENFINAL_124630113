package com.example.examen2_124630113.ui.viewmodel

import androidx.lifecycle.LiveData
import androidx.lifecycle.MutableLiveData
import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.example.examen2_124630113.data.model.Incidencia
import com.example.examen2_124630113.data.model.Resource
import com.example.examen2_124630113.data.repository.AuthRepository
import com.example.examen2_124630113.data.repository.IncidenciaRepository
import kotlinx.coroutines.launch

class IncidenciaViewModel(
    private val incidenciaRepository: IncidenciaRepository,
    private val authRepository: AuthRepository
) : ViewModel() {

    private val _incidenciasState = MutableLiveData<Resource<List<Incidencia>>>()
    val incidenciasState: LiveData<Resource<List<Incidencia>>> get() = _incidenciasState

    private val _actionState = MutableLiveData<Resource<String>>()
    val actionState: LiveData<Resource<String>> get() = _actionState

    fun cargarIncidencias() {
        _incidenciasState.value = Resource.Loading()
        viewModelScope.launch {
            val result = incidenciaRepository.getIncidencias()
            _incidenciasState.value = result
        }
    }

    fun crearIncidencia(titulo: String, descripcion: String) {
        if (titulo.isBlank() || descripcion.isBlank()) {
            _actionState.value = Resource.Error("El título y la descripción no pueden estar vacíos")
            return
        }

        _actionState.value = Resource.Loading()
        viewModelScope.launch {
            val result = incidenciaRepository.createIncidencia(titulo, descripcion)
            if (result is Resource.Success) {
                _actionState.value = Resource.Success("Incidencia creada exitosamente")
                cargarIncidencias()
            } else if (result is Resource.Error) {
                _actionState.value = Resource.Error(result.message ?: "Error al crear la incidencia", isUnauthorized = result.isUnauthorized)
            }
        }
    }

    fun actualizarIncidencia(id: Int, titulo: String, descripcion: String, estado: String) {
        if (titulo.isBlank() || descripcion.isBlank()) {
            _actionState.value = Resource.Error("El título y la descripción no pueden estar vacíos")
            return
        }

        _actionState.value = Resource.Loading()
        viewModelScope.launch {
            val result = incidenciaRepository.updateIncidencia(id, titulo, descripcion, estado)
            if (result is Resource.Success) {
                _actionState.value = Resource.Success("Incidencia actualizada exitosamente")
                cargarIncidencias()
            } else if (result is Resource.Error) {
                _actionState.value = Resource.Error(result.message ?: "Error al actualizar la incidencia", isUnauthorized = result.isUnauthorized)
            }
        }
    }

    /** Alterna Abierta <-> Resuelta con PATCH /api/incidencias/{id}/estado. */
    fun cambiarEstado(incidencia: Incidencia) {
        val nuevoEstado = if (incidencia.estado.equals("Resuelta", ignoreCase = true)) "Abierta" else "Resuelta"
        _actionState.value = Resource.Loading()
        viewModelScope.launch {
            val result = incidenciaRepository.cambiarEstado(incidencia.id, nuevoEstado)
            if (result is Resource.Success) {
                _actionState.value = Resource.Success("Estado cambiado a $nuevoEstado")
                cargarIncidencias()
            } else if (result is Resource.Error) {
                _actionState.value = Resource.Error(result.message ?: "Error al cambiar el estado", isUnauthorized = result.isUnauthorized)
            }
        }
    }

    fun eliminarIncidencia(id: Int) {
        _actionState.value = Resource.Loading()
        viewModelScope.launch {
            val result = incidenciaRepository.deleteIncidencia(id)
            if (result is Resource.Success) {
                _actionState.value = Resource.Success("Incidencia eliminada exitosamente")
                cargarIncidencias()
            } else if (result is Resource.Error) {
                _actionState.value = Resource.Error(result.message ?: "Error al eliminar la incidencia", isUnauthorized = result.isUnauthorized)
            }
        }
    }

    fun logout() {
        authRepository.logout()
    }
}
