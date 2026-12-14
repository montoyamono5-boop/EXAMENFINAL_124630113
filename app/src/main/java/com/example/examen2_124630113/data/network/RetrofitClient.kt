package com.example.examen2_124630113.data.network

import com.example.examen2_124630113.BuildConfig
import com.example.examen2_124630113.data.local.TokenManager
import okhttp3.OkHttpClient
import okhttp3.logging.HttpLoggingInterceptor
import retrofit2.Retrofit
import retrofit2.converter.gson.GsonConverterFactory
import java.util.concurrent.TimeUnit

object RetrofitClient {

    /**
     * URL de la API. Se configura en gradle.properties / local.properties (api.baseUrl),
     * por defecto http://10.0.2.2:5080/ (emulador). Ver README.
     */
    var BASE_URL = BuildConfig.API_BASE_URL + "api/"

    private var apiService: ApiService? = null
    private var currentBaseUrl: String = ""

    fun getApiService(tokenManager: TokenManager, baseUrl: String = BASE_URL): ApiService {
        if (apiService == null || currentBaseUrl != baseUrl) {
            currentBaseUrl = baseUrl
            val loggingInterceptor = HttpLoggingInterceptor().apply {
                // BASIC: método, URL y código. No vuelca cabeceras para no exponer el token en Logcat.
                level = if (BuildConfig.DEBUG) HttpLoggingInterceptor.Level.BASIC else HttpLoggingInterceptor.Level.NONE
            }

            val okHttpClient = OkHttpClient.Builder()
                .addInterceptor(AuthInterceptor(tokenManager))
                .addInterceptor(loggingInterceptor)
                .connectTimeout(15, TimeUnit.SECONDS)
                .readTimeout(15, TimeUnit.SECONDS)
                .writeTimeout(15, TimeUnit.SECONDS)
                .build()

            val retrofit = Retrofit.Builder()
                .baseUrl(if (baseUrl.endsWith("/")) baseUrl else "$baseUrl/")
                .client(okHttpClient)
                .addConverterFactory(GsonConverterFactory.create())
                .build()

            apiService = retrofit.create(ApiService::class.java)
        }
        return apiService!!
    }

    fun updateBaseUrl(newUrl: String) {
        BASE_URL = newUrl
        apiService = null
    }
}
