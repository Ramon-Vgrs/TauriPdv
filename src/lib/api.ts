const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5209'

export interface Product {
  id: number
  sku: string
  name: string
  price: number
  stockQuantity: number
  isActive: boolean
}

async function request<T>(path: string): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${path}`)

  if (!response.ok) {
    throw new Error(`API respondeu ${response.status} em ${path}.`)
  }

  return response.json() as Promise<T>
}

export function getHealth() {
  return request<{ status: string }>('/health')
}

export function getProducts() {
  return request<Product[]>('/api/products')
}
