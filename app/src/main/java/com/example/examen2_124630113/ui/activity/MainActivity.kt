package com.example.examen2_124630113.ui.activity

import android.content.Intent
import android.os.Bundle
import android.view.Menu
import android.view.MenuItem
import android.view.View
import android.widget.Toast
import androidx.activity.viewModels
import androidx.appcompat.app.AlertDialog
import androidx.appcompat.app.AppCompatActivity
import androidx.recyclerview.widget.LinearLayoutManager
import com.example.examen2_124630113.R
import com.example.examen2_124630113.data.local.TokenManager
import com.example.examen2_124630113.data.model.Incidencia
import com.example.examen2_124630113.data.model.Resource
import com.example.examen2_124630113.data.network.RetrofitClient
import com.example.examen2_124630113.data.network.SessionManager
import com.example.examen2_124630113.data.repository.AuthRepository
import com.example.examen2_124630113.data.repository.IncidenciaRepository
import com.example.examen2_124630113.databinding.ActivityMainBinding
import com.example.examen2_124630113.ui.adapter.IncidenciaAdapter
import com.example.examen2_124630113.ui.viewmodel.IncidenciaViewModel
import com.example.examen2_124630113.ui.viewmodel.ViewModelFactory

class MainActivity : AppCompatActivity() {

    private lateinit var binding: ActivityMainBinding
    private lateinit var adapter: IncidenciaAdapter
    private lateinit var tokenManager: TokenManager
    private var redirigiendoALogin = false

    private val viewModel: IncidenciaViewModel by viewModels {
        tokenManager = TokenManager(this)
        val apiService = RetrofitClient.getApiService(tokenManager)
        val authRepo = AuthRepository(apiService, tokenManager)
        val incidenciaRepo = IncidenciaRepository(apiService)
        ViewModelFactory(authRepo, incidenciaRepo)
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        binding = ActivityMainBinding.inflate(layoutInflater)
        setContentView(binding.root)

        setSupportActionBar(binding.toolbar)
        tokenManager = TokenManager(this)

        setupRecyclerView()
        setupListeners()
        observeViewModel()
        observeSessionEvents()

        if (savedInstanceState == null) viewModel.cargarIncidencias()
    }

    private fun setupRecyclerView() {
        adapter = IncidenciaAdapter(
            onEditClick = { incidencia -> showEditDialog(incidencia) },
            onDeleteClick = { incidencia -> confirmDelete(incidencia) },
            onCambiarEstadoClick = { incidencia -> viewModel.cambiarEstado(incidencia) }
        )
        binding.rvIncidencias.layoutManager = LinearLayoutManager(this)
        binding.rvIncidencias.adapter = adapter
    }

    private fun setupListeners() {
        binding.swipeRefresh.setOnRefreshListener {
            viewModel.cargarIncidencias()
        }

        binding.fabAdd.setOnClickListener {
            showCreateDialog()
        }
    }

    private fun observeViewModel() {
        viewModel.incidenciasState.observe(this) { resource ->
            when (resource) {
                is Resource.Loading -> {
                    // Carga inicial: indicador central + texto; recargas: indicador del SwipeRefresh.
                    if (adapter.itemCount == 0 && !binding.swipeRefresh.isRefreshing) {
                        binding.progressBar.visibility = View.VISIBLE
                        mostrarMensajeCentral(getString(R.string.cargando))
                    }
                }
                is Resource.Success -> {
                    binding.swipeRefresh.isRefreshing = false
                    binding.progressBar.visibility = View.GONE
                    val list = resource.data ?: emptyList()
                    adapter.submitList(list)
                    if (list.isEmpty()) mostrarMensajeCentral(getString(R.string.empty_incidencias))
                    else binding.tvEmpty.visibility = View.GONE
                }
                is Resource.Error -> {
                    binding.swipeRefresh.isRefreshing = false
                    binding.progressBar.visibility = View.GONE
                    if (resource.isUnauthorized) {
                        handleUnauthorized(resource.message)
                    } else {
                        val mensaje = resource.message ?: "Error al cargar datos"
                        Toast.makeText(this, mensaje, Toast.LENGTH_LONG).show()
                        // Error de conexión: se muestra en pantalla con la indicación para reintentar.
                        if (adapter.itemCount == 0) mostrarMensajeCentral("$mensaje\n\nDesliza hacia abajo para reintentar.")
                    }
                }
            }
        }

        viewModel.actionState.observe(this) { resource ->
            when (resource) {
                is Resource.Loading -> {
                    binding.progressBar.visibility = View.VISIBLE
                    binding.fabAdd.isEnabled = false
                }
                is Resource.Success -> {
                    binding.progressBar.visibility = View.GONE
                    binding.fabAdd.isEnabled = true
                    Toast.makeText(this, resource.data ?: "Operación exitosa", Toast.LENGTH_SHORT).show()
                }
                is Resource.Error -> {
                    binding.progressBar.visibility = View.GONE
                    binding.fabAdd.isEnabled = true
                    if (resource.isUnauthorized) {
                        handleUnauthorized(resource.message)
                    } else {
                        Toast.makeText(this, resource.message ?: "Error en la operación", Toast.LENGTH_LONG).show()
                    }
                }
            }
        }
    }

    private fun observeSessionEvents() {
        SessionManager.unauthorizedEvent.observe(this) { mensaje ->
            if (mensaje != null) {
                SessionManager.resetUnauthorizedEvent()
                handleUnauthorized(mensaje)
            }
        }
    }

    private fun mostrarMensajeCentral(texto: String) {
        binding.tvEmpty.text = texto
        binding.tvEmpty.visibility = View.VISIBLE
    }

    /** Sesión inválida o expirada (401): se borra el token y se vuelve al login con el motivo. */
    private fun handleUnauthorized(mensaje: String?) {
        if (redirigiendoALogin) return
        redirigiendoALogin = true
        viewModel.logout()
        irALogin(mensaje ?: "Sesión expirada o no válida. Inicie sesión nuevamente.")
    }

    private fun irALogin(mensaje: String?) {
        val intent = Intent(this, LoginActivity::class.java).apply {
            mensaje?.let { putExtra(LoginActivity.EXTRA_MENSAJE, it) }
            flags = Intent.FLAG_ACTIVITY_NEW_TASK or Intent.FLAG_ACTIVITY_CLEAR_TASK
        }
        startActivity(intent)
        finish()
    }

    private fun showCreateDialog() {
        val dialog = IncidenciaDialogFragment(incidenciaToEdit = null) { titulo, descripcion, _ ->
            viewModel.crearIncidencia(titulo, descripcion)
        }
        dialog.show(supportFragmentManager, IncidenciaDialogFragment.TAG)
    }

    private fun showEditDialog(incidencia: Incidencia) {
        val dialog = IncidenciaDialogFragment(incidenciaToEdit = incidencia) { titulo, descripcion, estado ->
            viewModel.actualizarIncidencia(incidencia.id, titulo, descripcion, estado)
        }
        dialog.show(supportFragmentManager, IncidenciaDialogFragment.TAG)
    }

    private fun confirmDelete(incidencia: Incidencia) {
        AlertDialog.Builder(this)
            .setTitle(R.string.confirm_delete_title)
            .setMessage(getString(R.string.confirm_delete_msg) + "\n\n\"${incidencia.titulo}\"")
            .setPositiveButton(R.string.btn_eliminar) { _, _ ->
                viewModel.eliminarIncidencia(incidencia.id)
            }
            .setNegativeButton(R.string.btn_cancelar, null)
            .show()
    }

    override fun onCreateOptionsMenu(menu: Menu?): Boolean {
        menuInflater.inflate(R.menu.main_menu, menu)
        return true
    }

    override fun onOptionsItemSelected(item: MenuItem): Boolean {
        return when (item.itemId) {
            R.id.action_logout -> {
                viewModel.logout()
                irALogin("Has cerrado la sesión.")
                true
            }
            else -> super.onOptionsItemSelected(item)
        }
    }
}
