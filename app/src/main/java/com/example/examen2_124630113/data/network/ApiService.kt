package com.example.examen2_124630113.data.network

import com.example.examen2_124630113.data.model.ActualizarIncidenciaRequest
import com.example.examen2_124630113.data.model.CambiarEstadoRequest
import com.example.examen2_124630113.data.model.CrearIncidenciaRequest
import com.example.examen2_124630113.data.model.Incidencia
import com.example.examen2_124630113.data.model.LoginRequest
import com.example.examen2_124630113.data.model.LoginResponse
import retrofit2.Response
import retrofit2.http.Body
import retrofit2.http.DELETE
import retrofit2.http.GET
import retrofit2.http.PATCH
import retrofit2.http.POST
import retrofit2.http.PUT
import retrofit2.http.Path

interface ApiService {

    @POST("auth/login")
    suspend fun login(@Body request: LoginRequest): Response<LoginResponse>

    @GET("incidencias")
    suspend fun getIncidencias(): Response<List<Incidencia>>

    @GET("incidencias/{id}")
    suspend fun getIncidenciaById(@Path("id") id: Int): Response<Incidencia>

    @POST("incidencias")
    suspend fun createIncidencia(@Body request: CrearIncidenciaRequest): Response<Incidencia>

    @PUT("incidencias/{id}")
    suspend fun updateIncidencia(
        @Path("id") id: Int,
        @Body request: ActualizarIncidenciaRequest
    ): Response<Incidencia>

    @PATCH("incidencias/{id}/estado")
    suspend fun cambiarEstado(
        @Path("id") id: Int,
        @Body request: CambiarEstadoRequest
    ): Response<Incidencia>

    @DELETE("incidencias/{id}")
    suspend fun deleteIncidencia(@Path("id") id: Int): Response<Unit>
}
