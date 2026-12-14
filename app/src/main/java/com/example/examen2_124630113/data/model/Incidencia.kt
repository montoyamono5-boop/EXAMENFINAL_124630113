package com.example.examen2_124630113.data.model

import com.google.gson.annotations.SerializedName

data class Incidencia(
    @SerializedName("id") val id: Int = 0,
    @SerializedName("titulo") val titulo: String,
    @SerializedName("descripcion") val descripcion: String,
    @SerializedName("estado") val estado: String = "Abierta",
    @SerializedName("fechaCreacion") val fechaCreacion: String? = null,
    @SerializedName("fechaActualizacion") val fechaActualizacion: String? = null
)

data class CrearIncidenciaRequest(
    @SerializedName("titulo") val titulo: String,
    @SerializedName("descripcion") val descripcion: String
)

data class ActualizarIncidenciaRequest(
    @SerializedName("titulo") val titulo: String,
    @SerializedName("descripcion") val descripcion: String,
    @SerializedName("estado") val estado: String
)

data class CambiarEstadoRequest(
    @SerializedName("estado") val estado: String
)
