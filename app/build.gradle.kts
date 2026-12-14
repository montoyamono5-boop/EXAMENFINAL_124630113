import java.util.Properties

plugins {
    alias(libs.plugins.android.application)
}

// URL base de la API (sin "/api/"). Prioridad: -Papi.baseUrl > local.properties > gradle.properties.
// Emulador: http://10.0.2.2:5080/   Dispositivo físico: http://<IP-del-PC>:5080/ (ver README).
val localProps = Properties().apply {
    val f = rootProject.file("local.properties")
    if (f.exists()) f.inputStream().use { load(it) }
}
val apiBaseUrl: String = (
    gradle.startParameter.projectProperties["api.baseUrl"]
        ?: localProps.getProperty("api.baseUrl")
        ?: providers.gradleProperty("api.baseUrl").orNull
        ?: "http://10.0.2.2:5080/"
    ).let { if (it.endsWith("/")) it else "$it/" }

android {
    namespace = "com.example.examen2_124630113"
    compileSdk = 35

    defaultConfig {
        applicationId = "com.example.examen2_124630113"
        minSdk = 24
        targetSdk = 35
        versionCode = 1
        versionName = "1.0"

        testInstrumentationRunner = "androidx.test.runner.AndroidJUnitRunner"
        buildConfigField("String", "API_BASE_URL", "\"$apiBaseUrl\"")
    }

    buildTypes {
        release {
            isMinifyEnabled = false
            proguardFiles(
                getDefaultProguardFile("proguard-android-optimize.txt"),
                "proguard-rules.pro"
            )
        }
    }
    compileOptions {
        sourceCompatibility = JavaVersion.VERSION_17
        targetCompatibility = JavaVersion.VERSION_17
    }
    buildFeatures {
        viewBinding = true
        buildConfig = true
    }
}

dependencies {
    implementation(libs.activity.ktx)
    implementation(libs.appcompat)
    implementation(libs.constraintlayout)
    implementation(libs.material)
    implementation(libs.swiperefreshlayout)

    // Gson & Retrofit & OkHttp
    implementation(libs.gson)
    implementation(libs.retrofit)
    implementation(libs.retrofit.converter.gson)
    implementation(libs.okhttp.logging)

    // Coroutines
    implementation(libs.kotlinx.coroutines.android)
    implementation(libs.kotlinx.coroutines.core)

    // Lifecycle & ViewModel
    implementation(libs.lifecycle.viewmodel.ktx)
    implementation(libs.lifecycle.livedata.ktx)
    implementation(libs.lifecycle.runtime.ktx)

    // Security Crypto
    implementation(libs.security.crypto)

    testImplementation(libs.junit)
    androidTestImplementation(libs.espresso.core)
    androidTestImplementation(libs.ext.junit)
}