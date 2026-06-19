import { useQuery } from '@tanstack/vue-query'
import { getHealth, getProducts } from '@/lib/api'

export function useHealthQuery() {
  return useQuery({
    queryKey: ['health'],
    queryFn: getHealth,
    staleTime: 15_000,
  })
}

export function useProductsQuery() {
  return useQuery({
    queryKey: ['products'],
    queryFn: getProducts,
    staleTime: 30_000,
  })
}
