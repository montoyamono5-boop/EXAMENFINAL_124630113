package com.example.examen2_124630113.data.network

import androidx.lifecycle.LiveData
import androidx.lifecycle.MutableLiveData

/**
 * Bus de eventos de sesión: cuando la API devuelve 401 en un endpoint protegido,
 * publica el mensaje a mostrar ("sesión expirada" / "sesión inválida").
 */
object SessionManager {
    private val _unauthorizedEvent = MutableLiveData<String?>()
    val unauthorizedEvent: LiveData<String?> get() = _unauthorizedEvent

    fun notifyUnauthorized(mensaje: String) {
        _unauthorizedEvent.postValue(mensaje)
    }

    /** Se llama al consumir el evento y tras un login correcto, para no arrastrar avisos viejos. */
    fun resetUnauthorizedEvent() {
        _unauthorizedEvent.postValue(null)
    }
}
