import { useEffect, useState } from 'react'
import { api, type ProductSummary } from '../api/client'
import type { LoadState } from './loadState'

export function useProducts(): LoadState<ProductSummary[]> {
    const [state, setState] = useState<LoadState<ProductSummary[]>>({ status: 'loading' })


    useEffect(() => {
        const controller = new AbortController()
        void (async () => {
            try {
                const { data, response } = await api.GET('/api/products', { signal: controller.signal })

                if (!data) {
                    throw new Error(`Response status: ${response.status}`)
                }
                setState({ status: 'loaded', data })
            }
            catch (err) {
                if (controller.signal.aborted) return
                console.error(err)
                setState({ status: 'error', message: err instanceof Error ? err.message : String(err) })
            }
        })()

        return () => controller.abort()
    }, [])

    return state
}





