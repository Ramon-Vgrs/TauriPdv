<script setup lang="ts">
import { computed } from 'vue'
import { storeToRefs } from 'pinia'
import Button from 'primevue/button'
import Card from 'primevue/card'
import Column from 'primevue/column'
import DataTable from 'primevue/datatable'
import Message from 'primevue/message'
import Tag from 'primevue/tag'
import Toolbar from 'primevue/toolbar'
import { useHealthQuery, useProductsQuery } from '@/composables/useDashboardQueries'
import { useAppStore } from '@/stores/app'

const appStore = useAppStore()
const { workstationName, operatorName, salesChannel } = storeToRefs(appStore)

const healthQuery = useHealthQuery()
const productsQuery = useProductsQuery()

const products = computed(() => productsQuery.data.value ?? [])
const apiOnline = computed(() => healthQuery.isSuccess.value && !healthQuery.isError.value)
const totalStock = computed(() => products.value.reduce((total, product) => total + product.stockQuantity, 0))
const inventoryValue = computed(() =>
  products.value.reduce((total, product) => total + product.stockQuantity * product.price, 0),
)

function formatCurrency(value: number) {
  return new Intl.NumberFormat('pt-BR', {
    style: 'currency',
    currency: 'BRL',
  }).format(value)
}

function refreshDashboard() {
  void healthQuery.refetch()
  void productsQuery.refetch()
}
</script>

<template>
  <main class="min-h-screen bg-slate-100 text-slate-950">
    <section class="border-b border-slate-200 bg-white">
      <div class="mx-auto max-w-7xl px-6 py-5">
        <Toolbar class="!border-0 !bg-transparent !p-0">
          <template #start>
            <div>
              <p class="text-sm font-medium text-teal-700">{{ salesChannel }}</p>
              <h1 class="mt-1 text-2xl font-semibold">TauriPdv</h1>
              <p class="mt-1 text-sm text-slate-500">{{ workstationName }} - {{ operatorName }}</p>
            </div>
          </template>

          <template #end>
            <div class="flex items-center gap-3">
              <Tag
                :severity="apiOnline ? 'success' : healthQuery.isLoading.value ? 'warn' : 'danger'"
                :value="apiOnline ? 'API online' : healthQuery.isLoading.value ? 'Verificando API' : 'API offline'"
              />
              <Button
                icon="pi pi-refresh"
                label="Atualizar"
                :loading="productsQuery.isFetching.value || healthQuery.isFetching.value"
                @click="refreshDashboard"
              />
            </div>
          </template>
        </Toolbar>
      </div>
    </section>

    <section class="mx-auto grid max-w-7xl gap-4 px-6 py-6 md:grid-cols-4">
      <Card>
        <template #content>
          <div class="flex items-center justify-between gap-4">
            <div>
              <p class="text-sm text-slate-500">API</p>
              <p class="mt-1 text-xl font-semibold">{{ apiOnline ? 'Operacional' : 'Sem conexao' }}</p>
            </div>
            <span class="flex size-11 items-center justify-center rounded-lg bg-teal-50 text-teal-700">
              <i class="pi pi-server" />
            </span>
          </div>
        </template>
      </Card>

      <Card>
        <template #content>
          <div class="flex items-center justify-between gap-4">
            <div>
              <p class="text-sm text-slate-500">Banco</p>
              <p class="mt-1 text-xl font-semibold">DbUp + SQL Server</p>
            </div>
            <span class="flex size-11 items-center justify-center rounded-lg bg-amber-50 text-amber-700">
              <i class="pi pi-database" />
            </span>
          </div>
        </template>
      </Card>

      <Card>
        <template #content>
          <div class="flex items-center justify-between gap-4">
            <div>
              <p class="text-sm text-slate-500">Produtos</p>
              <p class="mt-1 text-xl font-semibold">{{ products.length }}</p>
            </div>
            <span class="flex size-11 items-center justify-center rounded-lg bg-sky-50 text-sky-700">
              <i class="pi pi-box" />
            </span>
          </div>
        </template>
      </Card>

      <Card>
        <template #content>
          <div class="flex items-center justify-between gap-4">
            <div>
              <p class="text-sm text-slate-500">Estoque</p>
              <p class="mt-1 text-xl font-semibold">{{ totalStock }} itens</p>
            </div>
            <span class="flex size-11 items-center justify-center rounded-lg bg-indigo-50 text-indigo-700">
              <i class="pi pi-chart-bar" />
            </span>
          </div>
        </template>
      </Card>
    </section>

    <section class="mx-auto max-w-7xl px-6 pb-8">
      <Message v-if="healthQuery.isError.value || productsQuery.isError.value" severity="error" class="mb-4">
        Nao foi possivel carregar os dados da API. Confira se o backend esta em http://localhost:5209.
      </Message>

      <Card>
        <template #title>
          <div class="flex flex-col gap-2 md:flex-row md:items-center md:justify-between">
            <div>
              <h2 class="text-lg font-semibold">Catalogo inicial</h2>
              <p class="mt-1 text-sm font-normal text-slate-500">
                Dados carregados com TanStack Vue Query e migrados pelo DbUp.
              </p>
            </div>
            <div class="rounded-md bg-slate-100 px-3 py-2 text-sm text-slate-600">
              Valor em estoque: <strong>{{ formatCurrency(inventoryValue) }}</strong>
            </div>
          </div>
        </template>

        <template #content>
          <DataTable
            :value="products"
            :loading="productsQuery.isLoading.value"
            data-key="id"
            paginator
            :rows="5"
            striped-rows
            show-gridlines
            table-style="min-width: 48rem"
          >
            <Column field="sku" header="SKU" sortable>
              <template #body="{ data }">
                <span class="font-mono text-xs">{{ data.sku }}</span>
              </template>
            </Column>
            <Column field="name" header="Produto" sortable />
            <Column field="price" header="Preco" sortable>
              <template #body="{ data }">
                {{ formatCurrency(data.price) }}
              </template>
            </Column>
            <Column field="stockQuantity" header="Estoque" sortable />
            <Column field="isActive" header="Status">
              <template #body="{ data }">
                <Tag :severity="data.isActive ? 'success' : 'secondary'" :value="data.isActive ? 'Ativo' : 'Inativo'" />
              </template>
            </Column>
          </DataTable>
        </template>
      </Card>
    </section>
  </main>
</template>
